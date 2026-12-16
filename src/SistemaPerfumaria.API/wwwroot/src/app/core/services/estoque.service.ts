import { HttpClient, HttpParams } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';

import { environment } from '../../../environments/environment';
import {
  AjustarEstoque,
  AlertaEstoque,
  FiltroMovimentacoes,
  MovimentacaoEstoque,
  MovimentarEstoque,
} from '../models/estoque.model';

@Injectable({ providedIn: 'root' })
export class EstoqueService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = `${environment.apiUrl}/Estoque`;

  listarMovimentacoes(
    filtros: FiltroMovimentacoes = {},
  ): Observable<MovimentacaoEstoque[]> {
    let params = new HttpParams().set('limite', filtros.limite ?? 100);
    if (filtros.produtoId) params = params.set('produtoId', filtros.produtoId);
    if (filtros.tipo) params = params.set('tipo', filtros.tipo);
    if (filtros.de) params = params.set('de', filtros.de);
    if (filtros.ate) params = params.set('ate', filtros.ate);
    return this.http.get<MovimentacaoEstoque[]>(
      `${this.apiUrl}/movimentacoes`,
      { params },
    );
  }

  listarAlertas(): Observable<AlertaEstoque[]> {
    return this.http.get<AlertaEstoque[]>(`${this.apiUrl}/alertas`);
  }

  registrarEntrada(dados: MovimentarEstoque): Observable<MovimentacaoEstoque> {
    return this.http.post<MovimentacaoEstoque>(`${this.apiUrl}/entrada`, dados);
  }

  registrarSaida(dados: MovimentarEstoque): Observable<MovimentacaoEstoque> {
    return this.http.post<MovimentacaoEstoque>(`${this.apiUrl}/saida`, dados);
  }

  registrarAjuste(dados: AjustarEstoque): Observable<MovimentacaoEstoque> {
    return this.http.post<MovimentacaoEstoque>(`${this.apiUrl}/ajuste`, dados);
  }
}
