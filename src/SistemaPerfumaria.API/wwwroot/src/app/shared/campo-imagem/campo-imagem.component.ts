import { Component, OnDestroy, input, output, signal } from '@angular/core';

import { reduzirImagem } from '../../core/forms/reduzir-imagem';
import { ImagemAutenticadaDirective } from '../../core/http/imagem-autenticada.directive';

/**
 * Escolha de foto para produto ou marca. Não envia nada sozinho: avisa a tela quando há
 * foto nova ou pedido de remoção, e a tela envia depois de salvar o cadastro.
 */
@Component({
  selector: 'app-campo-imagem',
  standalone: true,
  imports: [ImagemAutenticadaDirective],
  template: `
    <div class="campo-imagem">
      <div class="moldura" [class.vazia]="!previa()">
        @if (previa(); as endereco) {
          <img [appImagemAutenticada]="endereco" [alt]="rotulo()" draggable="false" />
        } @else {
          <span aria-hidden="true">{{ icone() }}</span>
        }
      </div>
      <div class="acoes">
        <strong>{{ rotulo() }}</strong>
        <small>JPG, PNG ou WebP. A foto é reduzida automaticamente.</small>
        <div class="botoes">
          <label class="botao">
            {{ previa() ? 'Trocar foto' : 'Escolher foto' }}
            <input type="file" accept="image/*" (change)="aoEscolher($event)" />
          </label>
          @if (previa()) {
            <button type="button" class="botao texto-perigo" (click)="remover()">Remover</button>
          }
        </div>
        @if (erro()) {
          <small class="erro" role="alert">{{ erro() }}</small>
        }
      </div>
    </div>
  `,
  styles: `
    .campo-imagem { display: flex; align-items: center; gap: 16px; }
    .moldura { display: grid; flex: none; place-items: center; width: 96px; height: 96px; overflow: hidden; border: 1px solid var(--borda-forte); border-radius: 12px; background: var(--fundo-sutil); color: var(--texto-fraco); font-size: 28px; }
    .moldura img { width: 100%; height: 100%; object-fit: cover; user-select: none; -webkit-user-drag: none; pointer-events: none; }
    .acoes { display: grid; gap: 6px; min-width: 0; font-size: 12px; }
    .acoes strong { color: var(--texto-medio); }
    .acoes small { color: var(--texto-fraco); font-size: 11px; }
    .botoes { display: flex; flex-wrap: wrap; gap: 8px; }
    .botao { display: inline-flex; align-items: center; min-height: 34px; padding: 0 12px; border: 1px solid var(--borda-forte); border-radius: 8px; background: var(--fundo-card); color: var(--texto-medio); font: inherit; font-size: 12px; font-weight: 600; cursor: pointer; }
    .botao input { display: none; }
    .texto-perigo { color: var(--texto-perigo); }
    .erro { color: var(--texto-perigo); }
  `,
})
export class CampoImagemComponent implements OnDestroy {
  readonly rotulo = input('Foto');
  readonly icone = input('▣');
  /** Endereço da foto que já existe (ou nulo). */
  readonly urlAtual = input<string | null>(null);

  readonly escolhida = output<Blob>();
  readonly removida = output<void>();

  // Prévia da foto recém-escolhida. Nulo = mostra a foto atual.
  private readonly previaNova = signal<string | null>(null);
  private readonly removidaAgora = signal(false);
  readonly erro = signal('');

  previa(): string | null {
    if (this.removidaAgora()) return null;
    return this.previaNova() ?? this.urlAtual();
  }

  async aoEscolher(evento: Event): Promise<void> {
    const campo = evento.target as HTMLInputElement;
    const arquivo = campo.files?.[0];
    campo.value = '';
    if (!arquivo) return;

    this.erro.set('');
    try {
      const foto = await reduzirImagem(arquivo);
      this.trocarPrevia(URL.createObjectURL(foto));
      this.removidaAgora.set(false);
      this.escolhida.emit(foto);
    } catch (falha) {
      this.erro.set(falha instanceof Error ? falha.message : 'Não foi possível usar esta imagem.');
    }
  }

  remover(): void {
    this.trocarPrevia(null);
    this.removidaAgora.set(true);
    this.erro.set('');
    this.removida.emit();
  }

  ngOnDestroy(): void {
    this.trocarPrevia(null);
  }

  private trocarPrevia(nova: string | null): void {
    const antiga = this.previaNova();
    if (antiga) URL.revokeObjectURL(antiga);
    this.previaNova.set(nova);
  }
}
