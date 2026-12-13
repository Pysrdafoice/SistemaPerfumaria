export interface Nota {
  id: number;
  topico: string | null;
  texto: string | null;
  clienteId: number | null;
  nomeCliente: string | null;
  criadoEm: string;
}

export interface NotaCriar {
  topico: string | null;
  texto: string | null;
  clienteId: number | null;
}
