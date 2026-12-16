import { HttpClient, HttpParams } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import {
  ContaReceber,
  PagamentoCriar,
  ParcelaReceber,
} from '../models/recebimento.model';

@Injectable({ providedIn: 'root' })
export class RecebimentosService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = `${environment.apiUrl}/Parcelas`;

  listar(
    filtros: {
      clienteId?: number | null;
      situacao?: number | null;
      somenteVencidas?: boolean;
      de?: string;
      ate?: string;
      limite?: number;
    } = {},
  ): Observable<ContaReceber[]> {
    let params = new HttpParams().set('limite', filtros.limite ?? 500);
    if (filtros.clienteId) params = params.set('clienteId', filtros.clienteId);
    if (filtros.situacao) params = params.set('situacao', filtros.situacao);
    if (filtros.somenteVencidas) params = params.set('somenteVencidas', true);
    if (filtros.de) params = params.set('vencimentoDe', filtros.de);
    if (filtros.ate) params = params.set('vencimentoAte', filtros.ate);
    return this.http.get<ContaReceber[]>(this.apiUrl, { params });
  }

  obter(parcelaId: number): Observable<ParcelaReceber> {
    return this.http.get<ParcelaReceber>(`${this.apiUrl}/${parcelaId}`);
  }

  registrarPagamento(
    parcelaId: number,
    pagamento: PagamentoCriar,
  ): Observable<ParcelaReceber> {
    return this.http.post<ParcelaReceber>(
      `${this.apiUrl}/${parcelaId}/pagamentos`,
      pagamento,
    );
  }
}
