export enum TipoVenda {
  AVista = 1,
  Fiado = 2,
}
export enum SituacaoVenda {
  EmAberto = 1,
  Paga = 2,
  Cancelada = 3,
}
export enum FormaPagamento {
  Dinheiro = 1,
  Pix = 2,
  CartaoDebito = 3,
  CartaoCredito = 4,
}
export enum DecisaoCreditoFiado {
  Negar = 1,
  Autorizar = 2,
}

export interface ItemVenda {
  produtoId: number;
  produtoNome: string;
  quantidade: number;
  precoUnitario: number;
  subtotal: number;
}
export interface Pagamento {
  id: number;
  parcelaId: number;
  valor: number;
  formaPagamento: FormaPagamento;
  dataPagamento: string;
  usuarioId: number;
  criadoEm: string;
}
export interface ParcelaVenda {
  id: number;
  vendaId: number;
  numero: number;
  valor: number;
  valorPago: number;
  saldo: number;
  dataVencimento: string;
  situacao: number;
  emAtraso: boolean;
  pagamentos: Pagamento[];
}
export interface VendaResumo {
  id: number;
  criadoEm: string;
  clienteId: number | null;
  clienteNome: string | null;
  tipo: TipoVenda;
  situacao: SituacaoVenda;
  valorTotal: number;
  valorRecebido: number;
  valorEmAberto: number;
}
export interface Venda extends VendaResumo {
  canceladaEm: string | null;
  motivoCancelamento: string | null;
  decisaoCredito: DecisaoCreditoFiado | null;
  justificativaCredito: string | null;
  itens: ItemVenda[];
  parcelas: ParcelaVenda[];
}
export interface ItemVendaCriar {
  produtoId: number;
  quantidade: number;
}
export interface VendaCriar {
  chaveIdempotencia: string;
  clienteId: number | null;
  tipo: TipoVenda;
  formaPagamento: FormaPagamento | null;
  quantidadeParcelas: number | null;
  dataPrimeiroVencimento: string | null;
  decisaoCredito: DecisaoCreditoFiado | null;
  justificativaCredito: string | null;
  itens: ItemVendaCriar[];
}
export interface ContaReceber {
  parcelaId: number;
  vendaId: number;
  clienteId: number | null;
  clienteNome: string | null;
  numero: number;
  valor: number;
  valorPago: number;
  saldo: number;
  dataVencimento: string;
  situacao: number;
  emAtraso: boolean;
  diasEmAtraso: number;
}
