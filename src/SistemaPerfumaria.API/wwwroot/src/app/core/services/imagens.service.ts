import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable, of } from 'rxjs';

import { environment } from '../../../environments/environment';

export type TipoImagem = 'produto' | 'marca';

@Injectable({ providedIn: 'root' })
export class ImagensService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = `${environment.apiUrl}/Imagens`;

  /** Endereço da foto. A versão muda a cada envio e faz o navegador buscar a foto nova. */
  url(tipo: TipoImagem, id: number, versao: number | null | undefined): string | null {
    return versao ? `${this.apiUrl}/${tipo}/${id}?v=${versao}` : null;
  }

  enviar(tipo: TipoImagem, id: number, foto: Blob): Observable<{ imagemVersao: number }> {
    const formulario = new FormData();
    formulario.append('arquivo', foto, 'foto.jpg');
    return this.http.put<{ imagemVersao: number }>(`${this.apiUrl}/${tipo}/${id}`, formulario);
  }

  remover(tipo: TipoImagem, id: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${tipo}/${id}`);
  }

  /** Aplica o que a pessoa escolheu no formulário: foto nova, remoção ou nada. */
  aplicar(
    tipo: TipoImagem,
    id: number,
    fotoNova: Blob | null,
    remover: boolean,
  ): Observable<unknown> {
    if (fotoNova) return this.enviar(tipo, id, fotoNova);
    if (remover) return this.remover(tipo, id);
    return of(null);
  }
}
