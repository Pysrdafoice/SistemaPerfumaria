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
  const apiUrl = new URL(environment.apiUrl);
  const requisicaoUrl = new URL(requisicao.url, apiUrl);
  const caminhoBaseApi = apiUrl.pathname.replace(/\/+$/, '').toLowerCase();
  const caminhoRequisicao = requisicaoUrl.pathname.toLowerCase();
  const pertenceAApi =
    requisicaoUrl.origin === apiUrl.origin &&
    (caminhoRequisicao === caminhoBaseApi ||
      caminhoRequisicao.startsWith(`${caminhoBaseApi}/`));
  const ehEndpointAutenticacao =
    pertenceAApi &&
    [`${caminhoBaseApi}/auth/login`, `${caminhoBaseApi}/auth/cadastrar`].includes(
      caminhoRequisicao,
    );

  const requisicaoAutenticada =
    token && pertenceAApi && !ehEndpointAutenticacao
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
        !ehEndpointAutenticacao &&
        autenticacao.obterToken() === token
      ) {
        autenticacao.sair();
        if (router.url !== '/login') {
          const returnUrl =
            router.url === '/painel' || router.url.startsWith('/painel/')
              ? router.url
              : null;
          void router.navigate(
            ['/login'],
            returnUrl ? { queryParams: { returnUrl } } : undefined,
          );
        }
      }

      return throwError(() => erro);
    }),
  );
};
