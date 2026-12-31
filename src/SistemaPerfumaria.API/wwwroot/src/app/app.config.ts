import { registerLocaleData } from '@angular/common';
import localePt from '@angular/common/locales/pt';
import { LOCALE_ID, inject } from '@angular/core';
import { provideHttpClient, withInterceptors } from '@angular/common/http';
import { ApplicationConfig } from '@angular/core';
import { NavigationError, Router, provideRouter, withNavigationErrorHandler } from '@angular/router';

import { authInterceptor } from './core/http/auth.interceptor';
import { carregamentoInterceptor } from './core/http/carregamento.interceptor';
import { routes } from './app.routes';

registerLocaleData(localePt, 'pt-BR');

/**
 * Uma aba aberta antes de uma publicação pede arquivos que não existem mais, e a troca de tela falha.
 * Recarregar já na tela pedida traz a versão nova. Na primeira tela não recarrega, para não repetir sem fim.
 */
function abrirVersaoNova(falha: NavigationError): void {
  const arquivoAusente = /dynamically imported module|importing a module script failed/i.test(
    String(falha.error),
  );
  if (arquivoAusente && inject(Router).navigated) window.location.assign(falha.url);
}

export const appConfig: ApplicationConfig = {
  providers: [
    { provide: LOCALE_ID, useValue: 'pt-BR' },
    provideRouter(routes, withNavigationErrorHandler(abrirVersaoNova)),
    provideHttpClient(withInterceptors([carregamentoInterceptor, authInterceptor])),
  ],
};
