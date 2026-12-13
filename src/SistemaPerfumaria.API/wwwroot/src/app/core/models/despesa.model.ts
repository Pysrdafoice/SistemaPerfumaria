export interface Despesa {
  id: number;
  descricao: string;
  valor: number;
  dataDespesa: string;
  observacao: string | null;
  usuarioId: number;
  criadoEm: string;
}

export interface DespesaSalvar {
  descricao: string;
  valor: number;
  dataDespesa: string;
  observacao: string | null;
}
