import { isPlatformBrowser } from '@angular/common';
import { HttpClient } from '@angular/common/http';
import { inject, Injectable, PLATFORM_ID, signal } from '@angular/core';
import { Observable, tap } from 'rxjs';

import { environment } from '../../../environments/environment';
import { PRIVACY_VERSION } from '../politica/politica-privacidade';
import {
  CadastroRequest,
  CadastroResponse,
  LoginRequest,
  LoginResponse,
  MensagemResponse,
  RedefinirSenhaRequest,
} from './auth.models';

const TOKEN_KEY = 'minha_perfumaria_token';
const USER_KEY = 'minha_perfumaria_usuario';
const POLITICA_KEY = 'minha_perfumaria_politica_pendente';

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

  private readonly politicaPendenteSignal = signal(this.lerSessao(POLITICA_KEY) === '1');

  readonly nomeUsuario = this.nomeSignal.asReadonly();

  /** Verdadeiro enquanto o usuário não aceitar a versão vigente da Política de Privacidade. */
  readonly politicaPendente = this.politicaPendenteSignal.asReadonly();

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

  /** Cria a conta, sem iniciar sessão: a API envia antes o link de confirmação. */
  cadastrar(dados: CadastroRequest): Observable<CadastroResponse> {
    return this.http.post<CadastroResponse>(`${environment.apiUrl}/Auth/cadastrar`, dados);
  }

  /** Confirma o e-mail com o token do link. Não inicia sessão. */
  confirmarEmail(token: string): Observable<MensagemResponse> {
    return this.http.post<MensagemResponse>(`${environment.apiUrl}/Auth/confirmar-email`, { token });
  }

  /** Pede outro link de confirmação. A API responde igual exista ou não o cadastro. */
  reenviarConfirmacao(email: string): Observable<MensagemResponse> {
    return this.http.post<MensagemResponse>(`${environment.apiUrl}/Auth/reenviar-confirmacao`, { email });
  }

  /** Pede o código de 6 números por e-mail. A API responde igual exista ou não o e-mail. */
  solicitarRecuperacaoSenha(email: string): Observable<MensagemResponse> {
    return this.http.post<MensagemResponse>(`${environment.apiUrl}/Auth/esqueci-senha`, { email });
  }

  /** Troca a senha com o código recebido. Não inicia sessão: a pessoa entra depois com a senha nova. */
  redefinirSenha(dados: RedefinirSenhaRequest): Observable<MensagemResponse> {
    return this.http.post<MensagemResponse>(`${environment.apiUrl}/Auth/redefinir-senha`, dados);
  }

  /** Registra na API o aceite da política vigente e libera o painel. */
  aceitarPolitica(): Observable<void> {
    return this.http
      .post<void>(`${environment.apiUrl}/Politica/aceitar`, { versaoPolitica: PRIVACY_VERSION })
      .pipe(tap(() => this.definirPoliticaPendente(false)));
  }

  sair(): void {
    if (isPlatformBrowser(this.platformId)) {
      sessionStorage.removeItem(TOKEN_KEY);
      sessionStorage.removeItem(USER_KEY);
      sessionStorage.removeItem(POLITICA_KEY);
    }

    this.tokenSignal.set(null);
    this.nomeSignal.set(null);
    this.politicaPendenteSignal.set(false);
  }

  private definirPoliticaPendente(pendente: boolean): void {
    if (isPlatformBrowser(this.platformId)) {
      if (pendente) {
        sessionStorage.setItem(POLITICA_KEY, '1');
      } else {
        sessionStorage.removeItem(POLITICA_KEY);
      }
    }

    this.politicaPendenteSignal.set(pendente);
  }

  private salvarSessao(resposta: LoginResponse): void {
    if (isPlatformBrowser(this.platformId)) {
      sessionStorage.setItem(TOKEN_KEY, resposta.token);
      sessionStorage.setItem(USER_KEY, resposta.nome);
    }

    this.tokenSignal.set(resposta.token);
    this.nomeSignal.set(resposta.nome);
    this.definirPoliticaPendente(resposta.politicaPendente === true);
  }

  private lerSessao(chave: string): string | null {
    return isPlatformBrowser(this.platformId)
      ? sessionStorage.getItem(chave)
      : null;
  }
}
