import { registerLocaleData } from '@angular/common';
import { bootstrapApplication } from '@angular/platform-browser';
import localePtBr from '@angular/common/locales/pt';

import { AppComponent } from './app/app.component';
import { appConfig } from './app/app.config';

registerLocaleData(localePtBr);

bootstrapApplication(AppComponent, appConfig).catch((erro: unknown) => {
  console.error('Falha ao iniciar a aplicação:', erro);
});
