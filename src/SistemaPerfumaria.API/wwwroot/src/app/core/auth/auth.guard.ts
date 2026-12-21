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

  if (autenticacao.consumirRotaPermitida(rotaSolicitada)) {
    return true;
  }

  const rotaAtual = autenticacao.obterRotaAtual();
  if (!rotaAtual) {
    autenticacao.permitirNavegacao(rotaSolicitada);
    return true;
  }

  if (rotaAtual === rotaSolicitada) {
    return true;
  }

  return router.createUrlTree([rotaAtual]);
};

export const visitanteGuard: CanActivateFn = () => {
  const autenticacao = inject(AuthService);
  const router = inject(Router);

  return !autenticacao.autenticado() || router.createUrlTree(['/painel']);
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
