import { CommonModule } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import { Component, OnInit, inject, signal } from '@angular/core';
import {
  FormArray,
  FormBuilder,
  FormGroup,
  ReactiveFormsModule,
  Validators,
} from '@angular/forms';
import { forkJoin } from 'rxjs';

import { obterMensagemErroApi } from '../../core/http/api-error-message';
import {
  FiltroPedidoCompra,
  ModalidadePagamentoCompra,
  PedidoCompra,
  PedidoCompraCriar,
  SituacaoPedidoCompra,
} from '../../core/models/pedido-compra.model';
import { Marca, Produto } from '../../core/models/produto.model';
import { CatalogosService } from '../../core/services/catalogos.service';
import { PedidosCompraService } from '../../core/services/pedidos-compra.service';
import { ProdutosService } from '../../core/services/produtos.service';

/** Data de hoje no formato do campo de data (AAAA-MM-DD), pelo relógio local. */
function hojeIso(): string {
  const agora = new Date();
  const mes = String(agora.getMonth() + 1).padStart(2, '0');
  const dia = String(agora.getDate()).padStart(2, '0');
  return `${agora.getFullYear()}-${mes}-${dia}`;
}

function somarDias(dataIso: string, dias: number): string {
  const [ano, mes, dia] = dataIso.split('-').map(Number);
  const data = new Date(ano, mes - 1, dia + dias);
  const m = String(data.getMonth() + 1).padStart(2, '0');
  const d = String(data.getDate()).padStart(2, '0');
  return `${data.getFullYear()}-${m}-${d}`;
}

@Component({
  selector: 'app-compras',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './compras.component.html',
  styleUrl: './compras.component.scss',
})
export class ComprasComponent implements OnInit {
  private readonly pedidosService = inject(PedidosCompraService);
  private readonly catalogos = inject(CatalogosService);
  private readonly produtosService = inject(ProdutosService);
  private readonly formBuilder = inject(FormBuilder);

  readonly ModalidadePagamentoCompra = ModalidadePagamentoCompra;
  readonly SituacaoPedidoCompra = SituacaoPedidoCompra;

  readonly pedidos = signal<PedidoCompra[]>([]);
  readonly marcas = signal<Marca[]>([]);
  readonly produtos = signal<Produto[]>([]);
  readonly carregando = signal(false);
  readonly salvando = signal(false);
  readonly mostrarFormulario = signal(false);
  readonly pedidoEmPagamento = signal<PedidoCompra | null>(null);
  readonly pedidoAberto = signal<number | null>(null);
  readonly erro = signal('');
  readonly mensagem = signal('');

  readonly filtroMarca = signal<number | null>(null);
  readonly filtroSituacao = signal<FiltroPedidoCompra>(0);
  readonly filtros: { valor: FiltroPedidoCompra; texto: string }[] = [
    { valor: 0, texto: 'Todos' },
    { valor: 1, texto: 'A pagar' },
    { valor: 2, texto: 'Atrasados' },
    { valor: 3, texto: 'Pagos' },
  ];

  readonly formulario = this.formBuilder.nonNullable.group({
    marcaId: [0, [Validators.min(1)]],
    dataFaturamento: [hojeIso(), [Validators.required]],
    modalidade: [ModalidadePagamentoCompra.PosPago as number, [Validators.required]],
    dataVencimento: [''],
    percentualDesconto: [null as number | null, [Validators.min(0), Validators.max(100)]],
    pontos: [null as number | null, [Validators.min(0), Validators.max(100000), Validators.pattern(/^\d+$/)]],
    observacao: ['', [Validators.maxLength(300)]],
    itens: this.formBuilder.array<FormGroup>([]),
  });

  readonly formularioPagamento = this.formBuilder.nonNullable.group({
    dataPagamento: [hojeIso(), [Validators.required]],
    valorMulta: [0, [Validators.min(0)]],
    valorJuros: [0, [Validators.min(0)]],
  });

  get itens(): FormArray<FormGroup> {
    return this.formulario.controls.itens;
  }

  ngOnInit(): void {
    this.carregarTudo();
  }

  carregarTudo(): void {
    this.carregando.set(true);
    this.erro.set('');

    forkJoin({
      marcas: this.catalogos.listarMarcas(),
      produtos: this.produtosService.listar(),
    }).subscribe({
      next: ({ marcas, produtos }) => {
        this.marcas.set(marcas);
        this.produtos.set(produtos);
        this.carregarPedidos();
      },
      error: (erro: HttpErrorResponse) => {
        this.carregando.set(false);
        this.erro.set(obterMensagemErroApi(erro, 'Não foi possível carregar os dados.'));
      },
    });
  }

  carregarPedidos(): void {
    this.carregando.set(true);

    this.pedidosService.listar(this.filtroMarca(), this.filtroSituacao()).subscribe({
      next: (pedidos) => {
        this.pedidos.set(pedidos);
        this.carregando.set(false);
      },
      error: (erro: HttpErrorResponse) => {
        this.carregando.set(false);
        this.erro.set(obterMensagemErroApi(erro, 'Não foi possível carregar os pedidos.'));
      },
    });
  }

  filtrarMarca(valor: string): void {
    this.filtroMarca.set(valor ? Number(valor) : null);
    this.carregarPedidos();
  }

  filtrarSituacao(valor: FiltroPedidoCompra): void {
    this.filtroSituacao.set(valor);
    this.carregarPedidos();
  }

  // ---------- resumo

  totalAPagar(): number {
    return this.pedidos()
      .filter((p) => p.situacao === SituacaoPedidoCompra.AguardandoPagamento)
      .reduce((soma, p) => soma + p.valorTotal, 0);
  }

  totalAtrasado(): number {
    return this.pedidos()
      .filter((p) => p.emAtraso)
      .reduce((soma, p) => soma + p.valorTotal, 0);
  }

  situacaoTexto(pedido: PedidoCompra): string {
    if (pedido.situacao === SituacaoPedidoCompra.Pago) return 'Pago';
    return pedido.emAtraso ? 'Atrasado' : 'A pagar';
  }

  situacaoClasse(pedido: PedidoCompra): string {
    if (pedido.situacao === SituacaoPedidoCompra.Pago) return 'paid';
    return pedido.emAtraso ? 'late' : 'pending';
  }

  alternarDetalhes(pedido: PedidoCompra): void {
    this.pedidoAberto.set(this.pedidoAberto() === pedido.id ? null : pedido.id);
  }

  // ---------- novo pedido

  novoPedido(): void {
    this.pedidoEmPagamento.set(null);
    this.limparMensagens();
    this.formulario.reset({
      marcaId: 0,
      dataFaturamento: hojeIso(),
      modalidade: ModalidadePagamentoCompra.PosPago,
      dataVencimento: '',
      percentualDesconto: null,
      pontos: null,
      observacao: '',
    });
    this.itens.clear();
    this.mostrarFormulario.set(true);
  }

  fecharFormulario(): void {
    this.mostrarFormulario.set(false);
  }

  marcaDoPedido(): Marca | null {
    const id = Number(this.formulario.controls.marcaId.value);
    return this.marcas().find((marca) => marca.id === id) ?? null;
  }

  marcasAtivas(): Marca[] {
    return this.marcas().filter((marca) => marca.ativa);
  }

  produtosDaMarca(): Produto[] {
    const marca = this.marcaDoPedido();
    return marca
      ? this.produtos().filter((produto) => produto.ativo && produto.marcaId === marca.id)
      : [];
  }

  posPago(): boolean {
    return Number(this.formulario.controls.modalidade.value) === ModalidadePagamentoCompra.PosPago;
  }

  aoMudarMarca(): void {
    const marca = this.marcaDoPedido();
    this.formulario.controls.percentualDesconto.setValue(marca?.percentualDesconto ?? null);
    this.itens.clear();
    if (marca) this.adicionarItem();
    this.atualizarVencimento();
  }

  atualizarVencimento(): void {
    const controle = this.formulario.controls.dataVencimento;
    if (!this.posPago()) {
      controle.setValue('');
      return;
    }

    const prazo = this.marcaDoPedido()?.prazoPagamentoDias;
    const faturamento = this.formulario.controls.dataFaturamento.value;
    if (prazo !== null && prazo !== undefined && faturamento) {
      controle.setValue(somarDias(faturamento, prazo));
    }
  }

  adicionarItem(): void {
    this.itens.push(
      this.formBuilder.nonNullable.group({
        produtoId: [0, [Validators.min(1)]],
        quantidade: [1, [Validators.required, Validators.min(1), Validators.max(100000), Validators.pattern(/^\d+$/)]],
        precoRevista: [0, [Validators.required, Validators.min(0.01)]],
      }),
    );
  }

  removerItem(indice: number): void {
    this.itens.removeAt(indice);
  }

  aoEscolherProduto(indice: number): void {
    const linha = this.itens.at(indice);
    const produto = this.produtos().find((p) => p.id === Number(linha.controls['produtoId'].value));
    if (produto && produto.precoVenda > 0) {
      linha.controls['precoRevista'].setValue(produto.precoVenda);
    }
  }

  custoUnitario(indice: number): number {
    const desconto = Number(this.formulario.controls.percentualDesconto.value ?? 0);
    const preco = Number(this.itens.at(indice).controls['precoRevista'].value ?? 0);
    return Math.round(preco * (100 - desconto)) / 100;
  }

  subtotal(indice: number): number {
    const quantidade = Number(this.itens.at(indice).controls['quantidade'].value ?? 0);
    return Math.round(this.custoUnitario(indice) * quantidade * 100) / 100;
  }

  totalDoPedido(): number {
    return this.itens.controls.reduce((soma, _, indice) => soma + this.subtotal(indice), 0);
  }

  /** Aviso sobre o pedido mínimo da marca, quando ela tem um cadastrado. */
  avisoPedidoMinimo(): string {
    const minimo = this.marcaDoPedido()?.pedidoMinimoPontos;
    if (!minimo) return '';

    const pontos = this.formulario.controls.pontos.value;
    if (pontos === null || pontos === undefined) {
      return `Esta marca pede no mínimo ${minimo} pontos por pedido. Informe os pontos para conferir.`;
    }

    return pontos < minimo
      ? `O pedido somou ${pontos} pontos e o mínimo da marca é ${minimo}. Confira com a marca antes de fechar.`
      : '';
  }

  salvarPedido(): void {
    if (this.formulario.invalid || this.itens.length === 0 || this.salvando()) {
      this.formulario.markAllAsTouched();
      if (this.itens.length === 0) this.erro.set('Adicione ao menos um produto ao pedido.');
      return;
    }

    const valores = this.formulario.getRawValue();
    const modalidade = Number(valores.modalidade) as ModalidadePagamentoCompra;

    const dados: PedidoCompraCriar = {
      marcaId: Number(valores.marcaId),
      dataFaturamento: valores.dataFaturamento,
      modalidade,
      dataVencimento:
        modalidade === ModalidadePagamentoCompra.PosPago && valores.dataVencimento
          ? valores.dataVencimento
          : null,
      percentualDesconto: valores.percentualDesconto,
      pontos: valores.pontos,
      observacao: valores.observacao.trim() || null,
      itens: valores.itens.map((item) => ({
        produtoId: Number(item['produtoId']),
        quantidade: Number(item['quantidade']),
        precoRevista: Number(item['precoRevista']),
      })),
    };

    this.salvando.set(true);
    this.erro.set('');

    this.pedidosService.criar(dados).subscribe({
      next: () => {
        this.salvando.set(false);
        this.fecharFormulario();
        this.mensagem.set(
          modalidade === ModalidadePagamentoCompra.PrePago
            ? 'Pedido registrado. O estoque foi atualizado e a despesa foi lançada.'
            : 'Pedido registrado. O estoque foi atualizado e o boleto ficou a pagar.',
        );
        this.carregarTudo();
      },
      error: (erro: HttpErrorResponse) => {
        this.salvando.set(false);
        this.erro.set(obterMensagemErroApi(erro, 'Não foi possível registrar o pedido.'));
      },
    });
  }

  // ---------- pagamento do boleto

  abrirPagamento(pedido: PedidoCompra): void {
    this.mostrarFormulario.set(false);
    this.limparMensagens();
    this.pedidoEmPagamento.set(pedido);
    this.formularioPagamento.reset({ dataPagamento: hojeIso(), valorMulta: 0, valorJuros: 0 });
  }

  cancelarPagamento(): void {
    this.pedidoEmPagamento.set(null);
  }

  totalDoPagamento(pedido: PedidoCompra): number {
    const { valorMulta, valorJuros } = this.formularioPagamento.getRawValue();
    return pedido.valorProdutos + Number(valorMulta || 0) + Number(valorJuros || 0);
  }

  confirmarPagamento(): void {
    const pedido = this.pedidoEmPagamento();
    if (!pedido || this.formularioPagamento.invalid || this.salvando()) {
      this.formularioPagamento.markAllAsTouched();
      return;
    }

    const valores = this.formularioPagamento.getRawValue();
    this.salvando.set(true);
    this.erro.set('');

    this.pedidosService
      .pagar(pedido.id, {
        dataPagamento: valores.dataPagamento,
        valorMulta: Number(valores.valorMulta || 0),
        valorJuros: Number(valores.valorJuros || 0),
      })
      .subscribe({
        next: () => {
          this.salvando.set(false);
          this.pedidoEmPagamento.set(null);
          this.mensagem.set('Boleto pago. A despesa foi lançada.');
          this.carregarPedidos();
        },
        error: (erro: HttpErrorResponse) => {
          this.salvando.set(false);
          this.erro.set(obterMensagemErroApi(erro, 'Não foi possível registrar o pagamento.'));
        },
      });
  }

  private limparMensagens(): void {
    this.mensagem.set('');
    this.erro.set('');
  }
}
