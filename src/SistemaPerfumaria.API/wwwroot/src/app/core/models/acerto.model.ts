import { SituacaoPedidoCompra } from './pedido-compra.model';

export interface AcertoProduto {
  produtoId: number;
  nome: string;
  quantidadeVendida: number;
  valorVendido: number;
  custoVendido: number;
  lucro: number;
  estoqueAtual: number;
  valorEstoqueCusto: number;
  parado: boolean;
}

export interface AcertoBoleto {
  pedidoId: number;
  dataFaturamento: string;
  dataVencimento: string;
  situacao: SituacaoPedidoCompra;
  emAtraso: boolean;
  dataPagamento: string | null;
  valorProdutos: number;
  valorMulta: number;
  valorJuros: number;
  valorTotal: number;
}

export interface AcertoTotais {
  pedidosDoMes: number;
  comprasDoMes: number;
  boletosPagosNoMes: number;
  multaEJurosPagos: number;
  totalPagoNoMes: number;
  vencemNoMes: number;
  aindaAPagar: number;
  emAtraso: number;
  quantidadeVendida: number;
  valorVendido: number;
  custoVendido: number;
  lucro: number;
  unidadesEmEstoque: number;
  valorEstoqueCusto: number;
  valorEstoqueVenda: number;
  produtosParados: number;
}

export interface AcertoMarca extends AcertoTotais {
  marcaId: number | null;
  marca: string;
  produtos: AcertoProduto[];
  boletos: AcertoBoleto[];
}

export interface AcertoMensal {
  ano: number;
  mes: number;
  de: string;
  ate: string;
  marcas: AcertoMarca[];
  totais: AcertoTotais;
}
