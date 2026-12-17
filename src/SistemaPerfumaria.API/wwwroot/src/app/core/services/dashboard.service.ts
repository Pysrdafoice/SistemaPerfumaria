import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { forkJoin, map, Observable } from 'rxjs';

import { environment } from '../../../environments/environment';

export interface ResumoFinanceiro {
  faturamento: number;
  despesas: number;
  saldo: number;
  totalVendido: number;
  quantidadeVendas: number;
  contasAReceber: number;
  contasEmAtraso: number;
}

export interface AlertaEstoque {
  produtoId: number;
  produtoNome: string;
  marcaNome: string | null;
  quantidadeEstoque: number;
  estoqueMinimo: number;
  quantidadeDesejadaEstoque: number;
  quantidadeSugeridaReposicao: number;
}

export interface DashboardDados {
  financeiro: ResumoFinanceiro;
  alertasEstoque: AlertaEstoque[];
  quantidadeClientes: number;
  quantidadeProdutos: number;
}

@Injectable({ providedIn: 'root' })
export class DashboardService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = environment.apiUrl;

  obterDados(): Observable<DashboardDados> {
    return forkJoin({
      financeiro: this.http.get<ResumoFinanceiro>(
        `${this.apiUrl}/Financeiro/resumo`,
      ),
      alertasEstoque: this.http.get<AlertaEstoque[]>(
        `${this.apiUrl}/Estoque/alertas`,
      ),
      clientes: this.http.get<unknown[]>(`${this.apiUrl}/Clientes`),
      produtos: this.http.get<unknown[]>(`${this.apiUrl}/Produtos`),
    }).pipe(
      map(({ financeiro, alertasEstoque, clientes, produtos }) => ({
        financeiro,
        alertasEstoque,
        quantidadeClientes: clientes.length,
        quantidadeProdutos: produtos.length,
      })),
    );
  }
}
