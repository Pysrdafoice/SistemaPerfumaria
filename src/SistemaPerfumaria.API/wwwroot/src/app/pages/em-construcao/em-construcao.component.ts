import { Component, inject } from '@angular/core';
import { ActivatedRoute } from '@angular/router';

@Component({
  selector: 'app-em-construcao',
  standalone: true,
  template: `
    <section class="placeholder">
      <span class="eyebrow">MÓDULO DO SISTEMA</span>
      <h1>{{ titulo }}</h1>
      <p>Esta área será implementada na próxima etapa do projeto.</p>
    </section>
  `,
  styles: [
    `
      .placeholder {
        padding: 28px;
        border: 1px solid #eee7e5;
        border-radius: 14px;
        background: #fff;
      }
      .eyebrow {
        color: #a1848c;
        font-size: 10px;
        font-weight: 700;
        letter-spacing: 0.13em;
      }
      h1 {
        margin: 10px 0;
        color: #382d30;
        font-size: 26px;
      }
      p {
        color: #8d8083;
        font-size: 13px;
      }
    `,
  ],
})
export class EmConstrucaoComponent {
  private readonly route = inject(ActivatedRoute);
  readonly titulo = this.route.snapshot.data['titulo'] as string;
}
