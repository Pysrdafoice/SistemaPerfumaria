import { HttpClient, HttpParams } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';

import { environment } from '../../../environments/environment';
import { AcertoMensal } from '../models/acerto.model';

@Injectable({ providedIn: 'root' })
export class AcertosService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = `${environment.apiUrl}/Acertos`;

  mensal(ano: number, mes: number): Observable<AcertoMensal> {
    const params = new HttpParams().set('ano', ano).set('mes', mes);
    return this.http.get<AcertoMensal>(`${this.apiUrl}/mensal`, { params });
  }
}
