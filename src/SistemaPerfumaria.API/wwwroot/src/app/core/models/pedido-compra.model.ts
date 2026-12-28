export enum ModalidadePagamentoCompra {
  PosPago = 1,
  PrePago = 2,
}

export enum SituacaoPedidoCompra {
  AguardandoPagamento = 1,
  Pago = 2,
}

export type FiltroPedidoCompra = 0 | 1 | 2 | 3;

export interface ItemPedidoCompra {
  produtoId: number;
  produtoNome: string;
  quantidade: number;
  precoRevista: number;
  custoUnitario: number;
  subtotal: number;
}

export interface PedidoCompra {
  id: number;
  marcaId: number;
  marcaNome: string;
  dataFaturamento: string;
  modalidade: ModalidadePagamentoCompra;
  percentualDesconto: number;
  pontos: number | null;
  pedidoMinimoPontos: number | null;
  abaixoDoPedidoMinimo: boolean;
  dataVencimento: string;
  situacao: SituacaoPedidoCompra;
  emAtraso: boolean;
  dataPagamento: string | null;
  valorProdutos: number;
  valorMulta: number;
  valorJuros: number;
  valorTotal: number;
  observacao: string | null;
  itens: ItemPedidoCompra[];
  criadoEm: string;
}

export interface ItemPedidoCompraCriar {
  produtoId: number;
  quantidade: number;
  precoRevista: number;
}

export interface PedidoCompraCriar {
  marcaId: number;
  dataFaturamento: string;
  modalidade: ModalidadePagamentoCompra;
  dataVencimento: string | null;
  percentualDesconto: number | null;
  pontos: number | null;
  observacao: string | null;
  itens: ItemPedidoCompraCriar[];
}

export interface PagarPedidoCompra {
  dataPagamento: string;
  valorMulta: number;
  valorJuros: number;
}
