import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';

import { AuthService } from './auth.service';

export const authGuard: CanActivateFn = (_rota, state) => {
  const autenticacao = inject(AuthService);
  const router = inject(Router);
  const rotaSolicitada = state.url;

  if (!autenticacao.autenticado()) {
    return router.createUrlTree(['/login']);
  }

  if (rotaSolicitada === '/painel' || rotaSolicitada.startsWith('/painel/dashboard')) {
    autenticacao.permitirNavegacao('/painel/dashboard');
    return true;
  }

  autenticacao.permitirNavegacao('/painel/dashboard');
  return router.createUrlTree(['/painel/dashboard']);
};

export const visitanteGuard: CanActivateFn = () => {
  const router = inject(Router);
  return router.createUrlTree(['/']);
};

export const landingGuard: CanActivateFn = () => {
  const autenticacao = inject(AuthService);
  const router = inject(Router);

  if (!autenticacao.autenticado()) {
    return true;
  }

  const rotaAtual = autenticacao.obterRotaAtual();
  return rotaAtual
    ? router.createUrlTree([rotaAtual])
    : router.createUrlTree(['/painel/dashboard']);
};
