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

  if (!token || !pertenceAApi) {
    return proximo(requisicao);
  }

  const requisicaoAutenticada = requisicao.clone({
    setHeaders: {
      Authorization: `Bearer ${token}`,
    },
  });

  return proximo(requisicaoAutenticada).pipe(
    catchError((erro: unknown) => {
      // Token expirado ou inválido: encerra a sessão e volta ao login, em vez de deixar as telas falhando.
      if (erro instanceof HttpErrorResponse && erro.status === 401) {
        autenticacao.sair();
        void router.navigateByUrl('/login');
      }

      return throwError(() => erro);
    }),
  );
};
