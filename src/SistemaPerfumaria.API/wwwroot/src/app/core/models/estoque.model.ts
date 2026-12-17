export enum TipoMovimentacaoEstoque {
  Entrada = 1,
  Saida = 2,
  Ajuste = 3,
}

export interface MovimentacaoEstoque {
  id: number;
  produtoId: number;
  produtoNome: string;
  tipo: TipoMovimentacaoEstoque;
  quantidade: number;
  quantidadeAnterior: number;
  quantidadePosterior: number;
  observacao: string | null;
  usuarioId: number;
  usuarioNome: string;
  criadoEm: string;
  vendaId: number | null;
}

export interface MovimentarEstoque {
  produtoId: number;
  quantidade: number;
  observacao: string | null;
}

export interface AjustarEstoque {
  produtoId: number;
  quantidadeContada: number;
  observacao: string;
}

export interface AlertaEstoque {
  produtoId: number;
  produtoNome: string;
  marcaNome: string | null;
  categoriaNome: string | null;
  quantidadeEstoque: number;
  estoqueMinimo: number;
  quantidadeDesejadaEstoque: number;
  quantidadeSugeridaReposicao: number;
}

export interface FiltroMovimentacoes {
  produtoId?: number | null;
  tipo?: TipoMovimentacaoEstoque | null;
  de?: string | null;
  ate?: string | null;
  limite?: number;
}
