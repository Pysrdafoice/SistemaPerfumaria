import { computed, inject, Injectable, signal } from '@angular/core';
import {
  NavigationCancel,
  NavigationEnd,
  NavigationError,
  NavigationStart,
  Router,
} from '@angular/router';

/** Quanto tempo esperar antes de avisar que o servidor está demorando. */
const ESPERA_AVISO_SERVIDOR_MS = 5000;

/**
 * Estado do carregamento do sistema: abertura, troca de telas e chamadas à API.
 * Só guarda o estado; quem desenha é o AppComponent.
 */
@Injectable({ providedIn: 'root' })
export class CarregamentoService {
  private readonly router = inject(Router);

  private readonly navegando = signal(false);
  private readonly requisicoes = signal(0);
  private temporizador: ReturnType<typeof setTimeout> | null = null;

  /** Verdadeiro até a primeira tela terminar de abrir. */
  readonly primeiraCarga = signal(true);
  /** Verdadeiro quando a API está demorando (servidor acordando). */
  readonly servidorLento = signal(false);
  /** Mostra a barra fina no topo. */
  readonly ocupado = computed(() => this.navegando() || this.requisicoes() > 0);

  constructor() {
    this.router.events.subscribe((evento) => {
      if (evento instanceof NavigationStart) {
        this.navegando.set(true);
      } else if (
        evento instanceof NavigationEnd ||
        evento instanceof NavigationCancel ||
        evento instanceof NavigationError
      ) {
        this.navegando.set(false);
        this.primeiraCarga.set(false);
      }
    });
  }

  iniciarRequisicao(): void {
    const total = this.requisicoes() + 1;
    this.requisicoes.set(total);
    if (total === 1) {
      this.temporizador = setTimeout(
        () => this.servidorLento.set(true),
        ESPERA_AVISO_SERVIDOR_MS,
      );
    }
  }

  finalizarRequisicao(): void {
    const total = Math.max(0, this.requisicoes() - 1);
    this.requisicoes.set(total);
    if (total === 0) {
      if (this.temporizador) clearTimeout(this.temporizador);
      this.temporizador = null;
      this.servidorLento.set(false);
    }
  }
}
