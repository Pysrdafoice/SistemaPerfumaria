import { CurrencyPipe, DatePipe, DecimalPipe } from '@angular/common';
import { Component, computed, inject, OnInit, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { Subscription } from 'rxjs';

import { AlertaEstoque } from '../../core/models/estoque.model';
import {
  DashboardService,
  ExtratoPeriodo,
  FatiaVendas,
  RankingCliente,
  ResumoFinanceiro,
  VendasPorGrupo,
} from '../../core/services/dashboard.service';

const CHAVE_PASSOS_OCULTOS = 'minha_perfumaria_passos_ocultos';

/** Cores das fatias, na ordem. Combinam com o tema e têm contraste entre si. */
const CORES_FATIAS = ['var(--grafico-1)', 'var(--grafico-2)', 'var(--grafico-3)', '#6f8f86', '#9a86b3', '#b9aea9'];

type AgrupamentoGanhos = 'semana' | 'mes';
type PeriodoVendas = 'mes' | 'trimestre' | 'ano' | 'tudo';

export interface FatiaGrafico extends FatiaVendas {
  percentual: number;
  cor: string;
}

function dataIso(data: Date): string {
  const mes = String(data.getMonth() + 1).padStart(2, '0');
  const dia = String(data.getDate()).padStart(2, '0');
  return `${data.getFullYear()}-${mes}-${dia}`;
}

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [CurrencyPipe, DatePipe, DecimalPipe, RouterLink],
  templateUrl: './dashboard.component.html',
  styleUrl: './dashboard.component.scss',
})
export class DashboardComponent implements OnInit {
  private readonly dashboardService = inject(DashboardService);

  readonly carregando = signal(true);
  readonly erro = signal('');
  readonly resumo = signal<ResumoFinanceiro | null>(null);
  readonly alertasEstoque = signal<AlertaEstoque[]>([]);
  readonly mesAtual = dataIso(new Date()).slice(0, 7);
  readonly mesSelecionado = signal(this.mesAtual);
  readonly resumoCarregando = signal(false);
  readonly resumoErro = signal(false);
  private readonly vendasDoMesAtual = signal(0);
  private pedidoResumo?: Subscription;
  readonly quantidadeClientes = signal(0);
  readonly quantidadeProdutos = signal(0);
  readonly quantidadeMarcas = signal(0);
  readonly quantidadePedidosCompra = signal(0);
  private readonly passosOcultos = signal(this.lerPassosOcultos());

  /** Passo a passo de primeiros passos: cada etapa vira "feita" quando o dado existe no sistema. */
  readonly passos = computed(() => {
    const vendas = this.vendasDoMesAtual();
    const lista = [
      {
        titulo: 'Cadastre a marca que você revende',
        descricao:
          'A marca também é a fornecedora. Se quiser, informe o desconto de revendedora e o prazo do boleto.',
        rota: '/painel/catalogos',
        acao: 'Cadastrar marca',
        feito: this.quantidadeMarcas() > 0,
      },
      {
        titulo: 'Cadastre os produtos',
        descricao:
          'Se você já tem produtos em mãos, informe a quantidade: ela entra no estoque como a primeira entrada.',
        rota: '/painel/produtos',
        acao: 'Cadastrar produtos',
        feito: this.quantidadeProdutos() > 0,
      },
      {
        titulo: 'Registre o pedido de compra à marca',
        descricao:
          'Informe o que você comprou e o boleto. O estoque entra sozinho e você vê quanto deve e quando vence.',
        rota: '/painel/compras',
        acao: 'Registrar pedido',
        feito: this.quantidadePedidosCompra() > 0,
      },
      {
        titulo: 'Cadastre seus clientes',
        descricao: 'Assim você acompanha quem comprou e quem ficou com fiado.',
        rota: '/painel/clientes',
        acao: 'Cadastrar clientes',
        feito: this.quantidadeClientes() > 0,
      },
      {
        titulo: 'Registre a primeira venda',
        descricao: 'A venda acontece entre você e sua cliente. Aqui você só registra, à vista ou fiado.',
        rota: '/painel/vendas',
        acao: 'Registrar venda',
        feito: vendas > 0,
      },
    ];
    const atual = lista.findIndex((passo) => !passo.feito);
    return lista.map((passo, indice) => ({ ...passo, numero: indice + 1, atual: indice === atual }));
  });
  readonly passosConcluidos = computed(() => this.passos().filter((passo) => passo.feito).length);
  readonly mostrarPassos = computed(
    () => !this.passosOcultos() && this.passosConcluidos() < this.passos().length,
  );
  readonly hoje = new Date();

  // Ganhos por semana ou mês.
  readonly agrupamentoGanhos = signal<AgrupamentoGanhos>('semana');
  readonly ganhos = signal<ExtratoPeriodo[]>([]);
  readonly ganhosCarregando = signal(false);
  readonly ganhosErro = signal(false);
  readonly ganhoSelecionado = signal<number | null>(null);

  readonly maiorValorGanhos = computed(() =>
    Math.max(1, ...this.ganhos().flatMap((periodo) => [periodo.faturamento, periodo.despesas])),
  );
  readonly ganhoEscolhido = computed(() => {
    const lista = this.ganhos();
    if (lista.length === 0) return null;
    const indice = this.ganhoSelecionado() ?? lista.length - 1;
    return lista[Math.min(indice, lista.length - 1)];
  });
  readonly indiceGanhoEscolhido = computed(() => {
    const lista = this.ganhos();
    return Math.min(this.ganhoSelecionado() ?? lista.length - 1, lista.length - 1);
  });

  // Ranking de clientes e pizzas de vendas.
  readonly periodoVendas = signal<PeriodoVendas>('mes');
  readonly periodosVendas: { valor: PeriodoVendas; texto: string }[] = [
    { valor: 'mes', texto: 'Este mês' },
    { valor: 'trimestre', texto: '3 meses' },
    { valor: 'ano', texto: 'Este ano' },
    { valor: 'tudo', texto: 'Tudo' },
  ];
  readonly ranking = signal<RankingCliente[]>([]);
  readonly vendasPorGrupo = signal<VendasPorGrupo | null>(null);
  readonly vendasCarregando = signal(false);
  readonly vendasErro = signal(false);

  readonly maiorCompra = computed(() => Math.max(1, ...this.ranking().map((c) => c.valorComprado)));
  readonly fatiasCategorias = computed(() => this.montarFatias(this.vendasPorGrupo()?.categorias ?? []));
  readonly fatiasMarcas = computed(() => this.montarFatias(this.vendasPorGrupo()?.marcas ?? []));
  readonly gradienteCategorias = computed(() => this.montarGradiente(this.fatiasCategorias()));
  readonly gradienteMarcas = computed(() => this.montarGradiente(this.fatiasMarcas()));

  ngOnInit(): void {
    this.carregarDados();
    this.carregarGanhos();
    this.carregarVendas();
  }

  escolherAgrupamento(agrupamento: AgrupamentoGanhos): void {
    if (this.agrupamentoGanhos() === agrupamento) return;
    this.agrupamentoGanhos.set(agrupamento);
    this.carregarGanhos();
  }

  escolherPeriodoVendas(periodo: PeriodoVendas): void {
    if (this.periodoVendas() === periodo) return;
    this.periodoVendas.set(periodo);
    this.carregarVendas();
  }

  escolherGanho(indice: number): void {
    this.ganhoSelecionado.set(indice);
    // No gráfico por meses, tocar num mês também atualiza os cartões do topo.
    if (this.agrupamentoGanhos() === 'mes') {
      this.escolherMes(this.ganhos()[indice].inicio.slice(0, 7));
    }
  }

  escolherMes(mes: string): void {
    if (!mes || mes > this.mesAtual) return;
    this.mesSelecionado.set(mes);

    const [ano, numero] = mes.split('-').map(Number);
    const ate = mes === this.mesAtual ? dataIso(new Date()) : dataIso(new Date(ano, numero, 0));

    this.pedidoResumo?.unsubscribe();
    this.resumoCarregando.set(true);
    this.resumoErro.set(false);
    this.pedidoResumo = this.dashboardService.obterResumo(`${mes}-01`, ate).subscribe({
      next: (resumo) => {
        this.resumo.set(resumo);
        this.resumoCarregando.set(false);
      },
      error: () => {
        this.resumoErro.set(true);
        this.resumoCarregando.set(false);
      },
    });
  }

  carregarGanhos(): void {
    this.ganhosCarregando.set(true);
    this.ganhosErro.set(false);
    this.ganhoSelecionado.set(null);

    this.dashboardService.obterExtrato(this.agrupamentoGanhos()).subscribe({
      next: (lista) => {
        this.ganhos.set(lista);
        this.ganhosCarregando.set(false);
      },
      error: () => {
        this.ganhosErro.set(true);
        this.ganhosCarregando.set(false);
      },
    });
  }

  carregarVendas(): void {
    const { de, ate } = this.intervaloDoPeriodo(this.periodoVendas());
    this.vendasCarregando.set(true);
    this.vendasErro.set(false);

    this.dashboardService.obterRankingClientes(de, ate).subscribe({
      next: (lista) => this.ranking.set(lista),
      error: () => this.vendasErro.set(true),
    });
    this.dashboardService.obterVendasPorGrupo(de, ate).subscribe({
      next: (dados) => {
        this.vendasPorGrupo.set(dados);
        this.vendasCarregando.set(false);
      },
      error: () => {
        this.vendasErro.set(true);
        this.vendasCarregando.set(false);
      },
    });
  }

  private intervaloDoPeriodo(periodo: PeriodoVendas): { de: string | null; ate: string | null } {
    const agora = new Date();
    const ate = dataIso(agora);
    switch (periodo) {
      case 'mes':
        return { de: dataIso(new Date(agora.getFullYear(), agora.getMonth(), 1)), ate };
      case 'trimestre':
        return { de: dataIso(new Date(agora.getFullYear(), agora.getMonth() - 2, 1)), ate };
      case 'ano':
        return { de: dataIso(new Date(agora.getFullYear(), 0, 1)), ate };
      default:
        return { de: null, ate: null };
    }
  }

  private montarFatias(lista: FatiaVendas[]): FatiaGrafico[] {
    const total = lista.reduce((soma, fatia) => soma + fatia.valor, 0);
    if (total <= 0) return [];
    return lista.map((fatia, indice) => ({
      ...fatia,
      percentual: (fatia.valor / total) * 100,
      cor: CORES_FATIAS[indice % CORES_FATIAS.length],
    }));
  }

  private montarGradiente(fatias: FatiaGrafico[]): string {
    let acumulado = 0;
    const partes = fatias.map((fatia) => {
      const inicio = acumulado;
      acumulado += fatia.percentual;
      return `${fatia.cor} ${inicio.toFixed(2)}% ${acumulado.toFixed(2)}%`;
    });
    return partes.length > 0 ? `conic-gradient(${partes.join(', ')})` : 'none';
  }

  ocultarPassos(): void {
    this.passosOcultos.set(true);
    try {
      localStorage.setItem(CHAVE_PASSOS_OCULTOS, '1');
    } catch {
      // Sem armazenamento disponível: o card só some até recarregar a página.
    }
  }

  private lerPassosOcultos(): boolean {
    try {
      return localStorage.getItem(CHAVE_PASSOS_OCULTOS) === '1';
    } catch {
      return false;
    }
  }

  carregarDados(): void {
    this.carregando.set(true);
    this.erro.set('');

    this.dashboardService.obterDados().subscribe({
      next: (dados) => {
        this.resumo.set(dados.financeiro);
        this.vendasDoMesAtual.set(dados.financeiro.quantidadeVendas);
        this.mesSelecionado.set(this.mesAtual);
        this.alertasEstoque.set(dados.alertasEstoque);
        this.quantidadeClientes.set(dados.quantidadeClientes);
        this.quantidadeProdutos.set(dados.quantidadeProdutos);
        this.quantidadeMarcas.set(dados.quantidadeMarcas);
        this.quantidadePedidosCompra.set(dados.quantidadePedidosCompra);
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
