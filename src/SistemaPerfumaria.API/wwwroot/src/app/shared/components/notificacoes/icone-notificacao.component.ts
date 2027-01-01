import { Component, input } from '@angular/core';

import { PrioridadeNotificacao, TipoNotificacao } from '../../../core/models/notificacao.model';

/** Desenho do tipo, na cor da prioridade. É decorativo: o texto ao lado sempre diz as duas coisas. */
@Component({
  selector: 'app-icone-notificacao',
  standalone: true,
  host: {
    '[class.atencao]': 'prioridade() === Prioridade.Atencao',
    '[class.urgente]': 'prioridade() === Prioridade.Urgente',
  },
  template: `
    <svg viewBox="0 0 24 24" width="18" height="18" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true">
      @switch (tipo()) {
        @case (Tipo.BoletoAVencer) {
          <path d="M8 2v4M16 2v4M3 10h18M5 4h14a2 2 0 0 1 2 2v14a2 2 0 0 1-2 2H5a2 2 0 0 1-2-2V6a2 2 0 0 1 2-2z" />
        }
        @case (Tipo.BoletoVencido) {
          <path d="M10.3 3.9 1.8 18a2 2 0 0 0 1.7 3h17a2 2 0 0 0 1.7-3L13.7 3.9a2 2 0 0 0-3.4 0zM12 9v4M12 17h.01" />
        }
        @case (Tipo.ClienteAPagar) {
          <path d="M19 7V5a1 1 0 0 0-1-1H5a2 2 0 0 0 0 4h15a1 1 0 0 1 1 1v10a1 1 0 0 1-1 1H5a2 2 0 0 1-2-2V6M17 14h.01" />
        }
        @case (Tipo.PagamentoAtrasado) {
          <path d="M12 2a10 10 0 1 0 0 20 10 10 0 0 0 0-20zM15 9a2.5 2 0 0 0-2.5-1.5h-1a2.25 2.25 0 0 0 0 4.5h1a2.25 2.25 0 0 1 0 4.5h-1A2.5 2 0 0 1 9 15M12 5.5v2M12 16.5v2" />
        }
        @case (Tipo.EstoqueBaixo) {
          <path d="M21 8 12 3 3 8v8l9 5 9-5zM3 8l9 5 9-5M12 13v8" />
        }
        @case (Tipo.ProdutoEsgotado) {
          <path d="M21 11V8l-9-5-9 5v8l9 5 2-1.1M3 8l9 5 9-5M12 13v8M17 16l5 5M22 16l-5 5" />
        }
        @case (Tipo.AniversarioCliente) {
          <path d="M4 21v-8a2 2 0 0 1 2-2h12a2 2 0 0 1 2 2v8M2 21h20M4 16c1.3 1 2.7 1 4 0s2.7-1 4 0 2.7 1 4 0 2.7-1 4 0M8 8v3M12 8v3M16 8v3M8 5h.01M12 5h.01M16 5h.01" />
        }
        @default {
          <path d="M12 2a10 10 0 1 0 0 20 10 10 0 0 0 0-20zM12 16v-4M12 8h.01" />
        }
      }
    </svg>
  `,
  styles: `
    :host {
      display: grid;
      flex: 0 0 auto;
      width: 36px;
      height: 36px;
      place-items: center;
      border-radius: 10px;
      background: var(--fundo-info);
      color: var(--texto-info);
    }
    :host(.atencao) {
      background: var(--fundo-aviso);
      color: var(--texto-aviso);
    }
    :host(.urgente) {
      background: var(--fundo-perigo);
      color: var(--texto-perigo);
    }
  `,
})
export class IconeNotificacaoComponent {
  readonly tipo = input.required<TipoNotificacao>();
  readonly prioridade = input.required<PrioridadeNotificacao>();

  readonly Tipo = TipoNotificacao;
  readonly Prioridade = PrioridadeNotificacao;
}
