import { DOCUMENT } from '@angular/common';
import { computed, effect, inject, Injectable, signal } from '@angular/core';

export type Tema = 'claro' | 'escuro';

const CHAVE_TEMA = 'tema';

@Injectable({ providedIn: 'root' })
export class TemaService {
  private readonly documento = inject(DOCUMENT);
  private readonly temaAtual = signal<Tema>(this.descobrirTemaInicial());

  readonly tema = this.temaAtual.asReadonly();
  readonly escuro = computed(() => this.temaAtual() === 'escuro');

  constructor() {
    effect(() => this.aplicar(this.temaAtual()));
    this.acompanharTemaDoAparelho();
  }

  alternar(): void {
    this.definir(this.escuro() ? 'claro' : 'escuro');
  }

  definir(tema: Tema): void {
    this.temaAtual.set(tema);
    this.salvarEscolha(tema);
  }

  private aplicar(tema: Tema): void {
    const raiz = this.documento.documentElement;

    if (tema === 'escuro') {
      raiz.setAttribute('data-tema', 'escuro');
    } else {
      raiz.removeAttribute('data-tema');
    }
  }

  private descobrirTemaInicial(): Tema {
    const salvo = this.lerEscolha();

    if (salvo) {
      return salvo;
    }

    return this.aparelhoPrefereEscuro() ? 'escuro' : 'claro';
  }

  private acompanharTemaDoAparelho(): void {
    const consulta = this.consultaDoAparelho();

    consulta?.addEventListener('change', (evento) => {
      if (!this.lerEscolha()) {
        this.temaAtual.set(evento.matches ? 'escuro' : 'claro');
      }
    });
  }

  private aparelhoPrefereEscuro(): boolean {
    return this.consultaDoAparelho()?.matches ?? false;
  }

  private consultaDoAparelho(): MediaQueryList | null {
    const janela = this.documento.defaultView;

    return janela?.matchMedia?.('(prefers-color-scheme: dark)') ?? null;
  }

  private lerEscolha(): Tema | null {
    try {
      const valor = localStorage.getItem(CHAVE_TEMA);

      return valor === 'claro' || valor === 'escuro' ? valor : null;
    } catch {
      return null;
    }
  }

  private salvarEscolha(tema: Tema): void {
    try {
      localStorage.setItem(CHAVE_TEMA, tema);
    } catch {
      // Sem armazenamento, o tema vale apenas nesta visita.
    }
  }
}
