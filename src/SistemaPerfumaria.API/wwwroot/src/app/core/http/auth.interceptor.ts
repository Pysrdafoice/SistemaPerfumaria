import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { Router } from '@angular/router';
import { catchError, throwError } from 'rxjs';

import { environment } from '../../../environments/environment';
import { AuthService } from '../auth/auth.service';

export const authInterceptor: HttpInterceptorFn = (requisicao, proximo) => {
  const autenticacao = inject(AuthService);
  const router = inject(Router);
  const token = autenticacao.obterToken();
  const pertenceAApi = requisicao.url.startsWith(environment.apiUrl);
  const ehLogin = requisicao.url === `${environment.apiUrl}/Auth/login`;

  const requisicaoAutenticada =
    token && pertenceAApi
      ? requisicao.clone({
          setHeaders: {
            Authorization: `Bearer ${token}`,
          },
        })
      : requisicao;

  return proximo(requisicaoAutenticada).pipe(
    catchError((erro: unknown) => {
      if (
        erro instanceof HttpErrorResponse &&
        erro.status === 401 &&
        token &&
        pertenceAApi &&
        !ehLogin &&
        autenticacao.obterToken() === token
      ) {
        autenticacao.sair();
        if (router.url !== '/login') {
          void router.navigateByUrl('/login');
        }
      }

      return throwError(() => erro);
    }),
  );
};
