import { HttpClient, HttpParams } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';

import { environment } from '../../../environments/environment';
import {
  Categoria,
  Marca,
  Produto,
  ProdutoSalvar,
} from '../models/produto.model';

@Injectable({ providedIn: 'root' })
export class ProdutosService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = environment.apiUrl;

  listar(
    busca = '',
    categoriaId?: number | null,
    marcaId?: number | null,
  ): Observable<Produto[]> {
    let params = new HttpParams();
    if (busca.trim()) params = params.set('busca', busca.trim());
    if (categoriaId) params = params.set('categoriaId', categoriaId);
    if (marcaId) params = params.set('marcaId', marcaId);

    return this.http.get<Produto[]>(`${this.apiUrl}/Produtos`, { params });
  }

  listarCategorias(): Observable<Categoria[]> {
    return this.http.get<Categoria[]>(`${this.apiUrl}/Categorias`);
  }

  listarMarcas(): Observable<Marca[]> {
    return this.http.get<Marca[]>(`${this.apiUrl}/Marcas`);
  }

  criar(produto: ProdutoSalvar): Observable<Produto> {
    return this.http.post<Produto>(`${this.apiUrl}/Produtos`, produto);
  }

  atualizar(id: number, produto: ProdutoSalvar): Observable<Produto> {
    return this.http.put<Produto>(`${this.apiUrl}/Produtos/${id}`, produto);
  }

  excluir(id: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/Produtos/${id}`);
  }
}
