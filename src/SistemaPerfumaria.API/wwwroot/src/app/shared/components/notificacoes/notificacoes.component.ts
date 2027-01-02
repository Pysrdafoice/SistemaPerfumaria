import { DatePipe, DOCUMENT } from '@angular/common';
import {
  Component,
  computed,
  DestroyRef,
  ElementRef,
  HostListener,
  inject,
  signal,
  viewChild,
} from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { Router, RouterLink } from '@angular/router';
import { finalize, forkJoin, interval, of, Subscription } from 'rxjs';

import { FUSO_BRASILIA } from '../../../core/fuso-brasilia';
import { AuthService } from '../../../core/auth/auth.service';
import {
  aplicarLeitura,
  Notificacao,
  PrioridadeNotificacao,
  rotaDaNotificacao,
} from '../../../core/models/notificacao.model';
import { NotificacaoService } from '../../../core/services/notificacao.service';
import { IconeNotificacaoComponent } from './icone-notificacao.component';

const INTERVALO_MS = 60_000;
const RECENTES = 10;

/**
 * Sino do cabeçalho. Fica no AppShell, que só existe com a pessoa logada: ao sair, o componente é
 * destruído e leva junto a consulta periódica e a lista em memória.
 */
@Component({
  selector: 'app-notificacoes',
  standalone: true,
  imports: [DatePipe, RouterLink, IconeNotificacaoComponent],
  templateUrl: './notificacoes.component.html',
  styleUrl: './notificacoes.component.scss',
})
export class NotificacoesComponent {
  readonly fuso = FUSO_BRASILIA;
  private readonly servico = inject(NotificacaoService);
  private readonly autenticacao = inject(AuthService);
  private readonly router = inject(Router);
  private readonly documento = inject(DOCUMENT);
  private readonly destruicao = inject(DestroyRef);
  private readonly elemento = inject<ElementRef<HTMLElement>>(ElementRef).nativeElement;
  private readonly botaoSino = viewChild.required<ElementRef<HTMLButtonElement>>('sino');

  readonly Prioridade = PrioridadeNotificacao;

  readonly aberto = signal(false);
  readonly naoLidas = computed(() => this.servico.naoLidas() ?? 0);
  readonly notificacoes = signal<Notificacao[]>([]);
  readonly carregando = signal(false);
  readonly erro = signal<string | null>(null);
  readonly marcandoTodas = signal(false);

  readonly contador = computed(() => (this.naoLidas() > 99 ? '99+' : String(this.naoLidas())));
  readonly resumo = computed(() => {
    const quantidade = this.naoLidas();
    if (quantidade === 0) return 'nenhuma não lida';
    return quantidade === 1 ? '1 não lida' : `${quantidade} não lidas`;
  });

  private consulta?: Subscription;
  private ultimaConsulta = 0;

  constructor() {
    this.atualizar();
    interval(INTERVALO_MS)
      .pipe(takeUntilDestroyed())
      .subscribe(() => this.atualizarSePreciso());
    // Vale também para o que foi marcado na Central de Notificações.
    this.servico.leituraAlterada$.pipe(takeUntilDestroyed()).subscribe((id) => {
      this.notificacoes.update((itens) => aplicarLeitura(itens, id));
      this.atualizar(false);
    });
    this.destruicao.onDestroy(() => {
      this.consulta?.unsubscribe();
      this.servico.esquecerContador();
    });
  }

  alternar(): void {
    if (this.aberto()) {
      this.fechar();
      return;
    }

    this.aberto.set(true);
    this.atualizar();
  }

  fechar(): void {
    this.aberto.set(false);
    this.erro.set(null);
  }

  /**
   * Busca agora. Uma consulta em andamento é cancelada, para a resposta antiga não valer sobre a nova.
   * O aviso de espera só aparece quando foi a pessoa que pediu, e não a cada minuto.
   */
  atualizar(mostrarEspera = true): void {
    this.consulta?.unsubscribe();

    if (!this.autenticacao.autenticado()) {
      this.limpar();
      return;
    }

    const comLista = this.aberto();
    this.ultimaConsulta = Date.now();
    this.carregando.set(comLista && mostrarEspera);

    this.consulta = forkJoin({
      contador: this.servico.obterContador(),
      // Com o painel fechado, só o número do sino interessa.
      lista: comLista
        ? this.servico.listarNotificacoes({ tamanhoPagina: RECENTES })
        : of(null),
    })
      .pipe(finalize(() => this.carregando.set(false)))
      .subscribe({
        next: ({ lista }) => {
          this.erro.set(null);
          if (lista) this.notificacoes.set(lista.itens);
        },
        // Com o painel fechado a falha fica em silêncio: a próxima consulta tenta de novo.
        error: () => {
          if (comLista) this.erro.set('Não foi possível carregar as notificações.');
        },
      });
  }

  abrir(notificacao: Notificacao): void {
    if (!notificacao.lida) this.marcarComoLida(notificacao);

    // Abre a tela do módulo, e não o registro: se ele já foi excluído, a tela funciona do mesmo jeito.
    const rota = rotaDaNotificacao(notificacao);
    if (!rota) return;

    this.fechar();
    void this.router.navigateByUrl(rota);
  }

  marcarComoLida(notificacao: Notificacao): void {
    this.servico
      .marcarComoLida(notificacao.id)
      .pipe(takeUntilDestroyed(this.destruicao))
      .subscribe({
        error: () => this.erro.set('Não foi possível marcar a notificação como lida.'),
      });
  }

  marcarTodasComoLidas(): void {
    this.marcandoTodas.set(true);
    this.servico
      .marcarTodasComoLidas()
      .pipe(
        takeUntilDestroyed(this.destruicao),
        finalize(() => this.marcandoTodas.set(false)),
      )
      .subscribe({
        error: () => this.erro.set('Não foi possível marcar as notificações como lidas.'),
      });
  }

  pendente(notificacao: Notificacao): boolean {
    return !notificacao.lida && !notificacao.resolvida;
  }

  @HostListener('document:visibilitychange')
  aoMudarDeAba(): void {
    // Ao voltar para a aba, só consulta se um intervalo inteiro já passou.
    if (Date.now() - this.ultimaConsulta >= INTERVALO_MS) this.atualizarSePreciso();
  }

  @HostListener('document:click', ['$event'])
  aoClicarNaPagina(evento: Event): void {
    // composedPath, porque o botão clicado pode já ter saído da tela quando o evento chega aqui.
    if (this.aberto() && !evento.composedPath().includes(this.elemento)) this.fechar();
  }

  @HostListener('document:keydown.escape')
  aoPressionarEscape(): void {
    if (!this.aberto()) return;

    if (this.elemento.contains(this.documento.activeElement)) {
      this.botaoSino().nativeElement.focus();
    }
    this.fechar();
  }

  private atualizarSePreciso(): void {
    const emAndamento = this.consulta !== undefined && !this.consulta.closed;
    if (!this.documento.hidden && !emAndamento) this.atualizar(false);
  }

  private limpar(): void {
    this.aberto.set(false);
    this.servico.esquecerContador();
    this.notificacoes.set([]);
  }
}
