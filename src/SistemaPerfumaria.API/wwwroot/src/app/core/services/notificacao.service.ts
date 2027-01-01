import { HttpClient, HttpContext, HttpParams } from '@angular/common/http';
import { inject, Injectable, signal } from '@angular/core';
import { Observable, Subject, tap } from 'rxjs';

import { environment } from '../../../environments/environment';
import { SEM_BARRA_DE_CARREGAMENTO } from '../http/carregamento.interceptor';
import {
  ContadorNotificacoes,
  Notificacao,
  PrioridadeNotificacao,
  RespostaPaginada,
  TipoNotificacao,
} from '../models/notificacao.model';

@Injectable({ providedIn: 'root' })
export class NotificacaoService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = `${environment.apiUrl}/Notificacoes`;

  /** A consulta se repete sozinha: não pode acender a barra do topo a cada minuto. */
  private readonly context = new HttpContext().set(SEM_BARRA_DE_CARREGAMENTO, true);

  private readonly naoLidasSignal = signal<number | null>(null);
  private readonly leituraAlterada = new Subject<number | null>();

  /** Não lidas com pendência aberta, para o sino e a Central. Nulo enquanto não se sabe. */
  readonly naoLidas = this.naoLidasSignal.asReadonly();

  /** Avisa quem mostra notificações que uma (id) ou todas (nulo) foram lidas. */
  readonly leituraAlterada$ = this.leituraAlterada.asObservable();

  /** Da mais nova para a mais antiga, inclusive lidas e resolvidas. */
  listarNotificacoes(
    filtros: {
      tipo?: TipoNotificacao;
      prioridade?: PrioridadeNotificacao;
      lida?: boolean;
      pagina?: number;
      tamanhoPagina?: number;
    } = {},
  ): Observable<RespostaPaginada<Notificacao>> {
    let params = this.paginacao(filtros.pagina, filtros.tamanhoPagina);
    if (filtros.tipo) params = params.set('tipo', filtros.tipo);
    if (filtros.prioridade) params = params.set('prioridade', filtros.prioridade);
    if (filtros.lida !== undefined) params = params.set('lida', filtros.lida);
    return this.http.get<RespostaPaginada<Notificacao>>(this.apiUrl, {
      params,
      context: this.context,
    });
  }

  listarNaoLidas(pagina?: number, tamanhoPagina?: number): Observable<RespostaPaginada<Notificacao>> {
    return this.http.get<RespostaPaginada<Notificacao>>(`${this.apiUrl}/nao-lidas`, {
      params: this.paginacao(pagina, tamanhoPagina),
      context: this.context,
    });
  }

  obterContador(): Observable<ContadorNotificacoes> {
    return this.http
      .get<ContadorNotificacoes>(`${this.apiUrl}/contador`, { context: this.context })
      .pipe(tap(({ naoLidas }) => this.naoLidasSignal.set(naoLidas)));
  }

  buscarPorId(id: number): Observable<Notificacao> {
    return this.http.get<Notificacao>(`${this.apiUrl}/${id}`, { context: this.context });
  }

  marcarComoLida(id: number): Observable<void> {
    return this.http
      .patch<void>(`${this.apiUrl}/${id}/ler`, null, { context: this.context })
      .pipe(tap(() => this.leituraAlterada.next(id)));
  }

  marcarTodasComoLidas(): Observable<void> {
    return this.http
      .patch<void>(`${this.apiUrl}/ler-todas`, null, { context: this.context })
      .pipe(tap(() => this.leituraAlterada.next(null)));
  }

  /** Ao sair da conta, o número de uma pessoa não pode aparecer para a próxima. */
  esquecerContador(): void {
    this.naoLidasSignal.set(null);
  }

  private paginacao(pagina = 1, tamanhoPagina = 20): HttpParams {
    return new HttpParams().set('pagina', pagina).set('tamanhoPagina', tamanhoPagina);
  }
}
