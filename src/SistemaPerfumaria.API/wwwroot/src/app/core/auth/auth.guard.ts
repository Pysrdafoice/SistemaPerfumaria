import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';

import { AuthService } from './auth.service';

export const authGuard: CanActivateFn = (_rota, state) => {
  const autenticacao = inject(AuthService);
  const router = inject(Router);

  if (autenticacao.autenticado()) {
    return true;
  }

  return router.createUrlTree(['/login'], {
    queryParams: { returnUrl: state.url },
  });
};

export const visitanteGuard: CanActivateFn = () => {
  const autenticacao = inject(AuthService);
  const router = inject(Router);

  return autenticacao.autenticado()
    ? router.createUrlTree(['/painel/dashboard'])
    : true;
};

export const landingGuard: CanActivateFn = () => {
  const autenticacao = inject(AuthService);
  const router = inject(Router);

  return autenticacao.autenticado()
    ? router.createUrlTree(['/painel/dashboard'])
    : true;
};
