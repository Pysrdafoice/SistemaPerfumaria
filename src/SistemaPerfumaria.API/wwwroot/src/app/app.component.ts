import { Component, inject } from '@angular/core';
import { RouterOutlet } from '@angular/router';

import { CarregamentoService } from './core/carregamento/carregamento.service';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [RouterOutlet],
  template: `
    @if (carregamento.primeiraCarga()) {
      <div class="tela-carregamento" role="status" aria-live="polite">
        <div class="tela-carregamento__marca" aria-hidden="true"><span>MP</span></div>
        <p class="tela-carregamento__nome">Minha Perfumaria</p>
        <p class="tela-carregamento__texto">Carregando…</p>
      </div>
    }
    @if (carregamento.ocupado()) {
      <div class="barra-carregamento" aria-hidden="true"></div>
    }
    @if (carregamento.servidorLento()) {
      <p class="aviso-servidor" role="status">
        O servidor está acordando. Isso pode levar até 1 minuto na primeira vez.
      </p>
    }
    <router-outlet />
  `,
})
export class AppComponent {
  protected readonly carregamento = inject(CarregamentoService);
}
