import { isPlatformBrowser } from '@angular/common';
import { HttpClient } from '@angular/common/http';
import { inject, Injectable, PLATFORM_ID, signal } from '@angular/core';
import { Observable, tap } from 'rxjs';

import { environment } from '../../../environments/environment';
import { CadastroRequest, LoginRequest, LoginResponse } from './auth.models';

const TOKEN_KEY = 'minha_perfumaria_token';
const USER_KEY = 'minha_perfumaria_usuario';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly http = inject(HttpClient);
  private readonly platformId = inject(PLATFORM_ID);

  private readonly tokenSignal = signal(this.lerSessao(TOKEN_KEY));
  private readonly nomeSignal = signal(this.lerSessao(USER_KEY));

  readonly autenticado = (): boolean => Boolean(this.tokenSignal());
  readonly nomeUsuario = this.nomeSignal.asReadonly();

  obterToken(): string | null {
    return this.tokenSignal();
  }

  entrar(dados: LoginRequest): Observable<LoginResponse> {
    return this.http
      .post<LoginResponse>(`${environment.apiUrl}/Auth/login`, dados)
      .pipe(tap((resposta) => this.salvarSessao(resposta)));
  }

  cadastrar(dados: CadastroRequest): Observable<LoginResponse> {
    return this.http
      .post<LoginResponse>(`${environment.apiUrl}/Auth/cadastrar`, dados)
      .pipe(tap((resposta) => this.salvarSessao(resposta)));
  }

  sair(): void {
    if (isPlatformBrowser(this.platformId)) {
      sessionStorage.removeItem(TOKEN_KEY);
      sessionStorage.removeItem(USER_KEY);
    }

    this.tokenSignal.set(null);
    this.nomeSignal.set(null);
  }

  private salvarSessao(resposta: LoginResponse): void {
    if (isPlatformBrowser(this.platformId)) {
      sessionStorage.setItem(TOKEN_KEY, resposta.token);
      sessionStorage.setItem(USER_KEY, resposta.nome);
    }

    this.tokenSignal.set(resposta.token);
    this.nomeSignal.set(resposta.nome);
  }

  private lerSessao(chave: string): string | null {
    return isPlatformBrowser(this.platformId)
      ? sessionStorage.getItem(chave)
      : null;
  }
}
