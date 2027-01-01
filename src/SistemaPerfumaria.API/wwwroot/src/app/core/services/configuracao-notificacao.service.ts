import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';

import { environment } from '../../../environments/environment';
import {
  ConfiguracaoNotificacao,
  ConfiguracaoNotificacaoAtualizar,
} from '../models/configuracao-notificacao.model';

@Injectable({ providedIn: 'root' })
export class ConfiguracaoNotificacaoService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = `${environment.apiUrl}/configuracoes-notificacoes`;

  obterConfiguracoes(): Observable<ConfiguracaoNotificacao> {
    return this.http.get<ConfiguracaoNotificacao>(this.apiUrl);
  }

  atualizarConfiguracoes(
    dados: ConfiguracaoNotificacaoAtualizar,
  ): Observable<ConfiguracaoNotificacao> {
    return this.http.put<ConfiguracaoNotificacao>(this.apiUrl, dados);
  }

  restaurarPadrao(): Observable<ConfiguracaoNotificacao> {
    return this.http.post<ConfiguracaoNotificacao>(`${this.apiUrl}/restaurar-padrao`, null);
  }
}
