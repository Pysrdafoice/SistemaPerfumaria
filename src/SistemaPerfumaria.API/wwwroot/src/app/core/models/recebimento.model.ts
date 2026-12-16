export enum SituacaoParcela {
  Pendente = 1,
  ParcialmentePaga = 2,
  Paga = 3,
  Cancelada = 4,
}
export enum FormaPagamentoRecebimento {
  Dinheiro = 1,
  Pix = 2,
  CartaoDebito = 3,
  CartaoCredito = 4,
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
  situacao: SituacaoParcela;
  emAtraso: boolean;
  diasEmAtraso: number;
}

export interface PagamentoRecebido {
  id: number;
  parcelaId: number;
  valor: number;
  formaPagamento: FormaPagamentoRecebimento;
  dataPagamento: string;
  usuarioId: number;
  criadoEm: string;
}

export interface ParcelaReceber {
  id: number;
  vendaId: number;
  numero: number;
  valor: number;
  valorPago: number;
  saldo: number;
  dataVencimento: string;
  situacao: SituacaoParcela;
  emAtraso: boolean;
  pagamentos: PagamentoRecebido[];
}

export interface PagamentoCriar {
  chaveIdempotencia: string;
  valor: number;
  formaPagamento: FormaPagamentoRecebimento;
  dataPagamento: string | null;
}
