import {
  AfterViewInit,
  Component,
  ElementRef,
  HostListener,
  inject,
  signal,
  viewChild,
} from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { filter, finalize } from 'rxjs';
import { NavigationEnd, Router, RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { AuthService } from '../core/auth/auth.service';
import { PRIVACY_SECTIONS, PRIVACY_UPDATED_AT } from '../core/politica/politica-privacidade';
import { NotificacoesComponent } from '../shared/components/notificacoes/notificacoes.component';
import { AlternarTemaComponent } from './alternar-tema/alternar-tema.component';

@Component({
  selector: 'app-shell',
  standalone: true,
  imports: [RouterLink, RouterLinkActive, RouterOutlet, AlternarTemaComponent, NotificacoesComponent],
  templateUrl: './app-shell.component.html',
  styleUrl: './app-shell.component.scss',
})
export class AppShellComponent implements AfterViewInit {
  readonly autenticacao = inject(AuthService);
  private readonly router = inject(Router);

  /** Menu lateral em gaveta: só vale em celular e tablet. No computador a barra fica sempre aberta. */
  readonly menuAberto = signal(false);

  constructor() {
    // Ao escolher uma tela, a gaveta fecha sozinha.
    this.router.events
      .pipe(
        filter((evento) => evento instanceof NavigationEnd),
        takeUntilDestroyed(),
      )
      .subscribe(() => this.menuAberto.set(false));
  }

  /** Avisa que o menu lateral tem mais itens abaixo da parte visível. */
  readonly temMaisOpcoes = signal(false);
  private readonly navegacao = viewChild<ElementRef<HTMLElement>>('navegacao');

  ngAfterViewInit(): void {
    this.atualizarMaisOpcoes();
  }

  @HostListener('window:resize')
  atualizarMaisOpcoes(): void {
    const elemento = this.navegacao()?.nativeElement;
    if (elemento) this.verificarMaisOpcoes(elemento);
  }

  verificarMaisOpcoes(elemento: HTMLElement): void {
    const faltaRolar = elemento.scrollHeight - elemento.scrollTop - elemento.clientHeight;
    this.temMaisOpcoes.set(faltaRolar > 4);
  }

  rolarMenu(elemento: HTMLElement): void {
    elemento.scrollBy({ top: elemento.clientHeight * 0.7, behavior: 'smooth' });
  }

  alternarMenu(): void {
    this.menuAberto.update((aberto) => !aberto);
    // A gaveta só tem altura depois de aberta: confere de novo no próximo quadro.
    requestAnimationFrame(() => this.atualizarMaisOpcoes());
  }

  @HostListener('document:keydown.escape')
  fecharMenu(): void {
    this.menuAberto.set(false);
  }

  readonly secoesPolitica = PRIVACY_SECTIONS;
  readonly politicaAtualizadaEm = PRIVACY_UPDATED_AT;
  readonly aceitando = signal(false);
  readonly erroAceite = signal<string | null>(null);

  aceitarPolitica(): void {
    this.erroAceite.set(null);
    this.aceitando.set(true);

    this.autenticacao
      .aceitarPolitica()
      .pipe(finalize(() => this.aceitando.set(false)))
      .subscribe({
        error: () =>
          this.erroAceite.set(
            'Não foi possível registrar o aceite agora. Tente novamente em instantes.',
          ),
      });
  }

  sair(): void {
    this.autenticacao.sair();
    void this.router.navigateByUrl('/');
  }
}
