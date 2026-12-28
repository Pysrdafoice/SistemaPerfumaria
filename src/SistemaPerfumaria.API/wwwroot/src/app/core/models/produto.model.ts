export interface Produto {
  id: number;
  nome: string;
  descricao: string | null;
  codigoCatalogo: string | null;
  categoriaId: number | null;
  categoriaNome: string | null;
  marcaId: number | null;
  marcaNome: string | null;
  medida: number | null;
  unidade: UnidadeMedida | null;
  precoCusto: number;
  precoVenda: number;
  quantidadeEstoque: number;
  estoqueMinimo: number;
  quantidadeDesejadaEstoque: number;
  ativo: boolean;
  /** Quando o produto foi cadastrado (preenchido pelo sistema). */
  dataCadastro: string;
  /** Carimbo da foto atual. Nulo: o produto não tem foto. */
  imagemVersao: number | null;
}

export interface ProdutoSalvar {
  nome: string;
  descricao: string | null;
  codigoCatalogo: string | null;
  categoriaId: number | null;
  marcaId: number | null;
  medida: number | null;
  unidade: UnidadeMedida | null;
  precoCusto: number;
  precoVenda: number;
  quantidadeDesejadaEstoque: number;
  /** Só no cadastro: vira a primeira entrada de estoque. O estoque mínimo é automático (1). */
  quantidadeInicial?: number;
  ativo: boolean;
}

export interface Categoria {
  id: number;
  nome: string;
  ativa: boolean;
}

export interface Marca {
  id: number;
  nome: string;
  ativa: boolean;
  /** Desconto de revendedora sobre o preço de revista, em %. */
  percentualDesconto: number | null;
  /** Dias entre o faturamento do pedido e o vencimento do boleto. */
  prazoPagamentoDias: number | null;
  /** Pedido mínimo em pontos exigido pela marca. */
  pedidoMinimoPontos: number | null;
  /** Carimbo da foto atual. Nulo: a marca não tem foto. */
  imagemVersao: number | null;
}

export interface MarcaSalvar {
  nome: string;
  ativa: boolean;
  percentualDesconto: number | null;
  prazoPagamentoDias: number | null;
  pedidoMinimoPontos: number | null;
}

export interface CategoriaSalvar {
  nome: string;
  ativa: boolean;
}

export enum UnidadeMedida {
  Unidade = 1,
  Mililitro = 2,
  Litro = 3,
  Grama = 4,
  Quilograma = 5,
}
