import { DatePipe } from '@angular/common';
import { Component, computed, DestroyRef, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { Router, RouterLink } from '@angular/router';
import { finalize, forkJoin, Subscription } from 'rxjs';

import { FUSO_BRASILIA } from '../../core/fuso-brasilia';
import {
  aplicarLeitura,
  CATEGORIAS_NOTIFICACAO,
  categoriaDaNotificacao,
  Notificacao,
  PrioridadeNotificacao,
  rotaDaNotificacao,
  TipoNotificacao,
} from '../../core/models/notificacao.model';
import { NotificacaoService } from '../../core/services/notificacao.service';
import { IconeNotificacaoComponent } from '../../shared/components/notificacoes/icone-notificacao.component';

@Component({
  selector: 'app-notificacoes-page',
  standalone: true,
  imports: [DatePipe, IconeNotificacaoComponent, RouterLink],
  templateUrl: './notificacoes-page.component.html',
  styleUrl: './notificacoes-page.component.scss',
})
export class NotificacoesPageComponent {
  readonly fuso = FUSO_BRASILIA;
  private readonly servico = inject(NotificacaoService);
  private readonly router = inject(Router);
  private readonly destruicao = inject(DestroyRef);

  readonly Prioridade = PrioridadeNotificacao;
  readonly categorias = CATEGORIAS_NOTIFICACAO;
  readonly tamanhos = [10, 20, 50];
  readonly categoriaDe = categoriaDaNotificacao;
  readonly rotaDe = rotaDaNotificacao;

  // Nulo nos totais significa "não se sabe": a tela mostra um traço, nunca um zero inventado.
  readonly naoLidas = this.servico.naoLidas;
  readonly urgentes = signal<number | null>(null);
  readonly atencao = signal<number | null>(null);

  readonly tipo = signal<TipoNotificacao | null>(null);
  readonly prioridade = signal<PrioridadeNotificacao | null>(null);
  readonly lida = signal<boolean | null>(null);
  readonly temFiltro = computed(
    () => this.tipo() !== null || this.prioridade() !== null || this.lida() !== null,
  );

  readonly pagina = signal(1);
  readonly tamanhoPagina = signal(10);
  readonly totalItens = signal(0);
  readonly totalPaginas = signal(0);

  readonly notificacoes = signal<Notificacao[]>([]);
  readonly carregando = signal(false);
  readonly falhaAoCarregar = signal(false);
  readonly erroDaAcao = signal<string | null>(null);
  readonly marcandoTodas = signal(false);
  readonly detalheAberto = signal<number | null>(null);

  /** O contador não inclui as já resolvidas, que também podem estar por ler na lista. */
  readonly nadaParaLer = computed(
    () => this.naoLidas() === 0 && this.notificacoes().every((item) => item.lida),
  );

  private consulta?: Subscription;
  private consultaTotais?: Subscription;
  private consultaDetalhe?: Subscription;

  constructor() {
    this.carregar();
    this.carregarTotais();

    // Vale também para o que foi marcado no sino.
    this.servico.leituraAlterada$.pipe(takeUntilDestroyed()).subscribe((id) => {
      this.notificacoes.update((itens) => aplicarLeitura(itens, id));
      // Com filtro de leitura, o item pode ter saído da lista ou entrado nela.
      if (this.lida() !== null) this.carregar();
    });

    this.destruicao.onDestroy(() => {
      this.consulta?.unsubscribe();
      this.consultaTotais?.unsubscribe();
      this.consultaDetalhe?.unsubscribe();
    });
  }

  atualizar(): void {
    this.carregar();
    this.carregarTotais();
    this.servico
      .obterContador()
      .pipe(takeUntilDestroyed(this.destruicao))
      .subscribe({ error: () => undefined });
  }

  filtrarTipo(valor: string): void {
    this.tipo.set(valor ? Number(valor) : null);
    this.irPara(1);
  }

  filtrarPrioridade(valor: string): void {
    this.prioridade.set(valor ? Number(valor) : null);
    this.irPara(1);
  }

  filtrarLeitura(valor: string): void {
    this.lida.set(valor ? valor === 'lidas' : null);
    this.irPara(1);
  }

  limparFiltros(): void {
    this.tipo.set(null);
    this.prioridade.set(null);
    this.lida.set(null);
    this.irPara(1);
  }

  mudarTamanho(valor: string): void {
    this.tamanhoPagina.set(Number(valor));
    this.irPara(1);
  }

  irPara(pagina: number): void {
    this.pagina.set(pagina);
    this.carregar();
  }

  marcarComoLida(notificacao: Notificacao): void {
    this.erroDaAcao.set(null);
    this.servico
      .marcarComoLida(notificacao.id)
      .pipe(takeUntilDestroyed(this.destruicao))
      .subscribe({
        error: () => this.erroDaAcao.set('Não foi possível marcar a notificação como lida.'),
      });
  }

  marcarTodasComoLidas(): void {
    this.erroDaAcao.set(null);
    this.marcandoTodas.set(true);
    this.servico
      .marcarTodasComoLidas()
      .pipe(
        takeUntilDestroyed(this.destruicao),
        finalize(() => this.marcandoTodas.set(false)),
      )
      .subscribe({
        error: () => this.erroDaAcao.set('Não foi possível marcar as notificações como lidas.'),
      });
  }

  abrirModulo(notificacao: Notificacao, rota: string): void {
    // Sem takeUntilDestroyed: a tela fecha em seguida e a marcação precisa terminar.
    if (!notificacao.lida) {
      this.servico.marcarComoLida(notificacao.id).subscribe({ error: () => undefined });
    }
    void this.router.navigateByUrl(rota);
  }

  /** Abre ou fecha os detalhes, buscando de novo a notificação para mostrar a situação atual. */
  alternarDetalhe(id: number): void {
    this.consultaDetalhe?.unsubscribe();
    this.erroDaAcao.set(null);

    if (this.detalheAberto() === id) {
      this.detalheAberto.set(null);
      return;
    }

    this.detalheAberto.set(id);
    this.consultaDetalhe = this.servico.buscarPorId(id).subscribe({
      next: (atual) =>
        this.notificacoes.update((itens) => itens.map((item) => (item.id === id ? atual : item))),
      error: () => {
        this.detalheAberto.set(null);
        this.erroDaAcao.set('Não foi possível consultar os detalhes da notificação.');
      },
    });
  }

  private carregar(): void {
    this.consulta?.unsubscribe();
    this.consultaDetalhe?.unsubscribe();
    this.detalheAberto.set(null);
    this.erroDaAcao.set(null);
    this.falhaAoCarregar.set(false);
    this.carregando.set(true);

    this.consulta = this.servico
      .listarNotificacoes({
        tipo: this.tipo() ?? undefined,
        prioridade: this.prioridade() ?? undefined,
        lida: this.lida() ?? undefined,
        pagina: this.pagina(),
        tamanhoPagina: this.tamanhoPagina(),
      })
      .pipe(finalize(() => this.carregando.set(false)))
      .subscribe({
        next: (resposta) => {
          this.totalItens.set(resposta.totalItens);
          this.totalPaginas.set(resposta.totalPaginas);

          // A última página pode deixar de existir depois de marcar itens como lidos.
          if (resposta.totalPaginas > 0 && this.pagina() > resposta.totalPaginas) {
            this.irPara(resposta.totalPaginas);
            return;
          }

          this.notificacoes.set(resposta.itens);
        },
        error: () => {
          this.notificacoes.set([]);
          this.falhaAoCarregar.set(true);
        },
      });
  }

  /** A API devolve o total junto com a lista: pede um item só e usa o total. */
  private carregarTotais(): void {
    const total = (prioridade: PrioridadeNotificacao) =>
      this.servico.listarNotificacoes({ prioridade, tamanhoPagina: 1 });

    this.consultaTotais?.unsubscribe();
    this.consultaTotais = forkJoin({
      urgentes: total(PrioridadeNotificacao.Urgente),
      atencao: total(PrioridadeNotificacao.Atencao),
    }).subscribe({
      next: ({ urgentes, atencao }) => {
        this.urgentes.set(urgentes.totalItens);
        this.atencao.set(atencao.totalItens);
      },
      error: () => {
        this.urgentes.set(null);
        this.atencao.set(null);
      },
    });
  }
}
