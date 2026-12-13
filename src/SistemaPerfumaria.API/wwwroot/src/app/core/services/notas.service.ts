import { HttpClient, HttpParams } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';

import { environment } from '../../../environments/environment';
import { Nota, NotaCriar } from '../models/nota.model';

@Injectable({ providedIn: 'root' })
export class NotasService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = `${environment.apiUrl}/Notas`;

  listar(clienteId?: number | null): Observable<Nota[]> {
    let params = new HttpParams();
    if (clienteId) params = params.set('clienteId', clienteId);
    return this.http.get<Nota[]>(this.apiUrl, { params });
  }

  criar(nota: NotaCriar): Observable<Nota> {
    return this.http.post<Nota>(this.apiUrl, nota);
  }

  atualizar(id: number, nota: NotaCriar): Observable<Nota> {
    return this.http.put<Nota>(`${this.apiUrl}/${id}`, nota);
  }

  excluir(id: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`);
  }
}
