export interface Cliente {
  id: number;
  nome: string;
  telefone: string;
  email: string | null;
  nivel: number;
  ativo: boolean;
  dataCadastro: string;
  observacao: string | null;
}

export interface ClienteSalvar {
  nome: string;
  telefone: string;
  email: string | null;
  nivel: number;
  ativo: boolean;
  observacao: string | null;
}
