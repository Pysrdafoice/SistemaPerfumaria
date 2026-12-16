import { CurrencyPipe, DatePipe } from '@angular/common';
import { Component, inject, OnInit, signal } from '@angular/core';

import {
  AlertaEstoque,
  DashboardService,
  ResumoFinanceiro,
} from '../../core/services/dashboard.service';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [CurrencyPipe, DatePipe],
  templateUrl: './dashboard.component.html',
  styleUrl: './dashboard.component.scss',
})
export class DashboardComponent implements OnInit {
  private readonly dashboardService = inject(DashboardService);

  readonly carregando = signal(true);
  readonly erro = signal('');
  readonly resumo = signal<ResumoFinanceiro | null>(null);
  readonly alertasEstoque = signal<AlertaEstoque[]>([]);
  readonly quantidadeClientes = signal(0);
  readonly quantidadeProdutos = signal(0);
  readonly hoje = new Date();

  ngOnInit(): void {
    this.carregarDados();
  }

  carregarDados(): void {
    this.carregando.set(true);
    this.erro.set('');

    this.dashboardService.obterDados().subscribe({
      next: (dados) => {
        this.resumo.set(dados.financeiro);
        this.alertasEstoque.set(dados.alertasEstoque);
        this.quantidadeClientes.set(dados.quantidadeClientes);
        this.quantidadeProdutos.set(dados.quantidadeProdutos);
        this.carregando.set(false);
      },
      error: () => {
        this.erro.set(
          'Não foi possível carregar os dados. Verifique se a API está disponível e tente novamente.',
        );
        this.carregando.set(false);
      },
    });
  }
}
