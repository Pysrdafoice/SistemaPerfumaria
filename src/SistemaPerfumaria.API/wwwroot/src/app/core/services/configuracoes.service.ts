import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';

import { environment } from '../../../environments/environment';
import {
  ConfiguracaoNegocio,
  ConfiguracaoNegocioAtualizar,
} from '../models/configuracao-negocio.model';

@Injectable({ providedIn: 'root' })
export class ConfiguracoesService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = `${environment.apiUrl}/Configuracoes`;

  obter(): Observable<ConfiguracaoNegocio | null> {
    return this.http.get<ConfiguracaoNegocio | null>(this.apiUrl);
  }

  atualizar(
    dados: ConfiguracaoNegocioAtualizar,
  ): Observable<ConfiguracaoNegocio> {
    return this.http.put<ConfiguracaoNegocio>(this.apiUrl, dados);
  }
}
