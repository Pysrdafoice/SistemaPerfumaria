import { HttpClient, HttpParams } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';

import { environment } from '../../../environments/environment';
import {
  FiltroPedidoCompra,
  PagarPedidoCompra,
  PedidoCompra,
  PedidoCompraCriar,
} from '../models/pedido-compra.model';

@Injectable({ providedIn: 'root' })
export class PedidosCompraService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = `${environment.apiUrl}/PedidosCompra`;

  listar(marcaId: number | null, filtro: FiltroPedidoCompra): Observable<PedidoCompra[]> {
    let params = new HttpParams().set('filtro', filtro);
    if (marcaId) params = params.set('marcaId', marcaId);

    return this.http.get<PedidoCompra[]>(this.apiUrl, { params });
  }

  criar(dados: PedidoCompraCriar): Observable<PedidoCompra> {
    return this.http.post<PedidoCompra>(this.apiUrl, dados);
  }

  pagar(id: number, dados: PagarPedidoCompra): Observable<PedidoCompra> {
    return this.http.post<PedidoCompra>(`${this.apiUrl}/${id}/pagar`, dados);
  }
}
