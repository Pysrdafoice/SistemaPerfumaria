import { bootstrapApplication } from '@angular/platform-browser';

import { AppComponent } from './app/app.component';
import { appConfig } from './app/app.config';

// Imagens (e links que as envolvem) não podem ser arrastadas para fora da página.
document.addEventListener('dragstart', (evento) => {
  const alvo = evento.target;
  if (alvo instanceof Element && alvo.closest('img, svg, picture, canvas, a')) {
    evento.preventDefault();
  }
});

bootstrapApplication(AppComponent, appConfig).catch((erro: unknown) => {
  console.error('Falha ao iniciar a aplicação:', erro);
});
