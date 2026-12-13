import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';

import { AuthService } from './auth.service';

export const authGuard: CanActivateFn = () => {
  const autenticacao = inject(AuthService);
  const router = inject(Router);

  return autenticacao.autenticado() || router.createUrlTree(['/login']);
};

export const visitanteGuard: CanActivateFn = () => {
  const autenticacao = inject(AuthService);
  const router = inject(Router);

  return !autenticacao.autenticado() || router.createUrlTree(['/']);
};
