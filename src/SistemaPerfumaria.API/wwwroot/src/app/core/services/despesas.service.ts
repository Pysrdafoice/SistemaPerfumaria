import { HttpClient, HttpParams } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { Despesa, DespesaSalvar } from '../models/despesa.model';

@Injectable({ providedIn: 'root' })
export class DespesasService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = `${environment.apiUrl}/Despesas`;

  listar(
    filtros: {
      de?: string;
      ate?: string;
      busca?: string;
      limite?: number;
    } = {},
  ): Observable<Despesa[]> {
    let params = new HttpParams().set('limite', filtros.limite ?? 500);
    if (filtros.de) params = params.set('de', filtros.de);
    if (filtros.ate) params = params.set('ate', filtros.ate);
    if (filtros.busca?.trim())
      params = params.set('busca', filtros.busca.trim());
    return this.http.get<Despesa[]>(this.apiUrl, { params });
  }

  obter(id: number): Observable<Despesa> {
    return this.http.get<Despesa>(`${this.apiUrl}/${id}`);
  }

  criar(despesa: DespesaSalvar): Observable<Despesa> {
    return this.http.post<Despesa>(this.apiUrl, despesa);
  }

  atualizar(id: number, despesa: DespesaSalvar): Observable<Despesa> {
    return this.http.put<Despesa>(`${this.apiUrl}/${id}`, despesa);
  }

  excluir(id: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`);
  }
}
