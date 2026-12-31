import { HttpClient, HttpContext } from '@angular/common/http';
import { Directive, ElementRef, OnDestroy, effect, inject, input } from '@angular/core';
import { Subscription } from 'rxjs';

import { SEM_BARRA_DE_CARREGAMENTO } from './carregamento.interceptor';

/**
 * Mostra uma foto da API. A tag de imagem não envia o token de login, então a foto é buscada
 * pelo HttpClient (que passa pelo interceptor) quando se aproxima da área visível.
 */
@Directive({
  selector: 'img[appImagemAutenticada]',
  standalone: true,
})
export class ImagemAutenticadaDirective implements OnDestroy {
  /** Endereço da foto na API, ou `blob:` de uma foto recém-escolhida no computador. */
  readonly endereco = input.required<string>({ alias: 'appImagemAutenticada' });

  private readonly http = inject(HttpClient);
  private readonly imagem = inject<ElementRef<HTMLImageElement>>(ElementRef).nativeElement;

  private busca?: Subscription;
  private observador?: IntersectionObserver;
  private enderecoLocal: string | null = null;

  constructor() {
    effect(() => {
      const endereco = this.endereco();
      this.limpar();

      if (endereco.startsWith('blob:')) {
        this.imagem.src = endereco;
        return;
      }

      this.observador = new IntersectionObserver(
        (entradas) => {
          if (!entradas.some((entrada) => entrada.isIntersecting)) return;
          this.observador?.disconnect();
          this.buscar(endereco);
        },
        { rootMargin: '200px' },
      );
      this.observador.observe(this.imagem);
    });
  }

  ngOnDestroy(): void {
    this.limpar();
  }

  private buscar(endereco: string): void {
    this.busca = this.http
      .get(endereco, {
        responseType: 'blob',
        context: new HttpContext().set(SEM_BARRA_DE_CARREGAMENTO, true),
      })
      .subscribe({
        next: (foto) => {
          this.enderecoLocal = URL.createObjectURL(foto);
          this.imagem.src = this.enderecoLocal;
        },
        // Sem a foto, o navegador mostra o texto alternativo.
        error: () => undefined,
      });
  }

  private limpar(): void {
    this.observador?.disconnect();
    this.busca?.unsubscribe();
    this.imagem.removeAttribute('src');
    if (this.enderecoLocal) URL.revokeObjectURL(this.enderecoLocal);
    this.enderecoLocal = null;
  }
}
