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
  estoqueMinimo: number;
  quantidadeDesejadaEstoque: number;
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
}

export interface MarcaSalvar {
  nome: string;
  ativa: boolean;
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
