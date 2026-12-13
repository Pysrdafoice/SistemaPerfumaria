export interface ConfiguracaoNegocio {
  id: number;
  nomeEstabelecimento: string;
  nomeResponsavel: string | null;
  telefone: string | null;
  email: string | null;
  endereco: string | null;
}

export interface ConfiguracaoNegocioAtualizar {
  nomeEstabelecimento: string;
  nomeResponsavel: string | null;
  telefone: string | null;
  email: string | null;
  endereco: string | null;
}
