import { HttpClient, HttpParams } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';

import { environment } from '../../../environments/environment';
import { Cliente, ClienteSalvar } from '../models/cliente.model';

@Injectable({ providedIn: 'root' })
export class ClientesService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = `${environment.apiUrl}/Clientes`;

  listar(busca = ''): Observable<Cliente[]> {
    let params = new HttpParams();

    if (busca.trim()) {
      params = params.set('busca', busca.trim());
    }

    return this.http.get<Cliente[]>(this.apiUrl, { params });
  }

  criar(cliente: ClienteSalvar): Observable<Cliente> {
    return this.http.post<Cliente>(this.apiUrl, cliente);
  }

  atualizar(id: number, cliente: ClienteSalvar): Observable<Cliente> {
    return this.http.put<Cliente>(`${this.apiUrl}/${id}`, cliente);
  }

  excluir(id: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`);
  }
}
