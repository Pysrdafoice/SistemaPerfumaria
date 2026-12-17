import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';

import { environment } from '../../../environments/environment';
import {
  Categoria,
  CategoriaSalvar,
  Marca,
  MarcaSalvar,
} from '../models/produto.model';

@Injectable({ providedIn: 'root' })
export class CatalogosService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = environment.apiUrl;

  listarMarcas(): Observable<Marca[]> {
    return this.http.get<Marca[]>(`${this.apiUrl}/Marcas`);
  }

  criarMarca(dados: MarcaSalvar): Observable<Marca> {
    return this.http.post<Marca>(`${this.apiUrl}/Marcas`, dados);
  }

  atualizarMarca(id: number, dados: MarcaSalvar): Observable<Marca> {
    return this.http.put<Marca>(`${this.apiUrl}/Marcas/${id}`, dados);
  }

  excluirMarca(id: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/Marcas/${id}`);
  }

  listarCategorias(): Observable<Categoria[]> {
    return this.http.get<Categoria[]>(`${this.apiUrl}/Categorias`);
  }

  criarCategoria(dados: CategoriaSalvar): Observable<Categoria> {
    return this.http.post<Categoria>(`${this.apiUrl}/Categorias`, dados);
  }

  atualizarCategoria(id: number, dados: CategoriaSalvar): Observable<Categoria> {
    return this.http.put<Categoria>(`${this.apiUrl}/Categorias/${id}`, dados);
  }

  excluirCategoria(id: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/Categorias/${id}`);
  }
}
