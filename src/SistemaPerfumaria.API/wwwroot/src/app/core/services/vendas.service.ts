import { HttpClient, HttpParams } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { ContaReceber } from '../models/recebimento.model';
import {
  Venda,
  VendaCriar,
  VendaResumo,
} from '../models/venda.model';

@Injectable({ providedIn: 'root' })
export class VendasService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = environment.apiUrl;

  listar(
    filtros: {
      tipo?: number | null;
      situacao?: number | null;
      de?: string;
      ate?: string;
    } = {},
  ): Observable<VendaResumo[]> {
    let params = new HttpParams().set('limite', 200);
    if (filtros.tipo) params = params.set('tipo', filtros.tipo);
    if (filtros.situacao) params = params.set('situacao', filtros.situacao);
    if (filtros.de) params = params.set('de', filtros.de);
    if (filtros.ate) params = params.set('ate', filtros.ate);
    return this.http.get<VendaResumo[]>(`${this.apiUrl}/Vendas`, { params });
  }

  obter(id: number): Observable<Venda> {
    return this.http.get<Venda>(`${this.apiUrl}/Vendas/${id}`);
  }
  criar(venda: VendaCriar): Observable<Venda> {
    return this.http.post<Venda>(`${this.apiUrl}/Vendas`, venda);
  }
  cancelar(id: number, motivo: string): Observable<Venda> {
    return this.http.post<Venda>(`${this.apiUrl}/Vendas/${id}/cancelar`, {
      motivo,
    });
  }

  listarParcelasVencidas(clienteId: number): Observable<ContaReceber[]> {
    const params = new HttpParams()
      .set('clienteId', clienteId)
      .set('somenteVencidas', true)
      .set('limite', 500);
    return this.http.get<ContaReceber[]>(`${this.apiUrl}/Parcelas`, { params });
  }
}
