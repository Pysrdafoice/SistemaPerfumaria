import { HttpClient, HttpParams } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { forkJoin, map, Observable } from 'rxjs';

import { environment } from '../../../environments/environment';
import { AlertaEstoque } from '../models/estoque.model';

export interface ResumoFinanceiro {
  faturamento: number;
  despesas: number;
  saldo: number;
  totalVendido: number;
  quantidadeVendas: number;
  contasAReceber: number;
  contasEmAtraso: number;
}

export interface ExtratoPeriodo {
  inicio: string;
  fim: string;
  faturamento: number;
  despesas: number;
  saldo: number;
  totalVendido: number;
  quantidadeVendas: number;
}

export interface RankingCliente {
  clienteId: number;
  nome: string;
  quantidadeCompras: number;
  valorComprado: number;
  ultimaCompra: string;
}

export interface FatiaVendas {
  nome: string;
  valor: number;
  quantidade: number;
}

export interface VendasPorGrupo {
  totalVendido: number;
  categorias: FatiaVendas[];
  marcas: FatiaVendas[];
}

export interface DashboardDados {
  financeiro: ResumoFinanceiro;
  alertasEstoque: AlertaEstoque[];
  quantidadeClientes: number;
  quantidadeProdutos: number;
  quantidadeMarcas: number;
  quantidadePedidosCompra: number;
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
      marcas: this.http.get<unknown[]>(`${this.apiUrl}/Marcas`),
      pedidosCompra: this.http.get<unknown[]>(`${this.apiUrl}/PedidosCompra`, {
        params: { limite: 1 },
      }),
    }).pipe(
      map(({ financeiro, alertasEstoque, clientes, produtos, marcas, pedidosCompra }) => ({
        financeiro,
        alertasEstoque,
        quantidadeClientes: clientes.length,
        quantidadeProdutos: produtos.length,
        quantidadeMarcas: marcas.length,
        quantidadePedidosCompra: pedidosCompra.length,
      })),
    );
  }

  /** Totais de um período (datas no formato AAAA-MM-DD). */
  obterResumo(de: string, ate: string): Observable<ResumoFinanceiro> {
    return this.http.get<ResumoFinanceiro>(`${this.apiUrl}/Financeiro/resumo`, {
      params: this.periodo(de, ate),
    });
  }

  /** Recebido e despesas por semana (últimas 8) ou por mês (últimos 6). */
  obterExtrato(agrupamento: 'semana' | 'mes'): Observable<ExtratoPeriodo[]> {
    const params = new HttpParams().set('agrupamento', agrupamento === 'semana' ? 1 : 2);
    return this.http.get<ExtratoPeriodo[]>(`${this.apiUrl}/Financeiro/extrato`, { params });
  }

  obterRankingClientes(de: string | null, ate: string | null): Observable<RankingCliente[]> {
    return this.http.get<RankingCliente[]>(`${this.apiUrl}/Painel/ranking-clientes`, {
      params: this.periodo(de, ate).set('limite', 10),
    });
  }

  obterVendasPorGrupo(de: string | null, ate: string | null): Observable<VendasPorGrupo> {
    return this.http.get<VendasPorGrupo>(`${this.apiUrl}/Painel/vendas-por-grupo`, {
      params: this.periodo(de, ate),
    });
  }

  private periodo(de: string | null, ate: string | null): HttpParams {
    let params = new HttpParams();
    if (de) params = params.set('de', de);
    if (ate) params = params.set('ate', ate);
    return params;
  }
}
