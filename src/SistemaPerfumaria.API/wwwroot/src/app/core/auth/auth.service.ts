import { isPlatformBrowser } from '@angular/common';
import { HttpClient } from '@angular/common/http';
import { inject, Injectable, PLATFORM_ID, signal } from '@angular/core';
import { Observable, tap } from 'rxjs';

import { environment } from '../../../environments/environment';
import { CadastroRequest, LoginRequest, LoginResponse } from './auth.models';

const TOKEN_KEY = 'minha_perfumaria_token';
const USER_KEY = 'minha_perfumaria_usuario';

/** Lê o "exp" do JWT. Token ilegível é tratado como expirado. */
function tokenExpirado(token: string): boolean {
  try {
    const payload = token.split('.')[1].replace(/-/g, '+').replace(/_/g, '/');
    const { exp } = JSON.parse(atob(payload)) as { exp?: number };
    return typeof exp !== 'number' || exp * 1000 <= Date.now();
  } catch {
    return true;
  }
}

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly http = inject(HttpClient);
  private readonly platformId = inject(PLATFORM_ID);

  private readonly tokenSignal = signal(this.lerSessao(TOKEN_KEY));
  private readonly nomeSignal = signal(this.lerSessao(USER_KEY));

  readonly nomeUsuario = this.nomeSignal.asReadonly();

  autenticado(): boolean {
    return this.obterToken() !== null;
  }

  /** Devolve o token da sessão; se já expirou, encerra a sessão e devolve null. */
  obterToken(): string | null {
    const token = this.tokenSignal();
    if (token && tokenExpirado(token)) {
      this.sair();
      return null;
    }

    return token;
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
