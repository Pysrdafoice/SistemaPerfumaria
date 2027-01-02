export interface ConfiguracaoNotificacaoAtualizar {
  notificarBoletos: boolean;
  diasAntecedenciaBoletos: number;
  notificarBoletosVencidos: boolean;
  notificarContasReceber: boolean;
  diasAntecedenciaContasReceber: number;
  notificarPagamentosAtrasados: boolean;
  notificarEstoqueBaixo: boolean;
  notificarProdutosEsgotados: boolean;
  notificarAniversarios: boolean;
  receberResumoEmail: boolean;
}

/** Mesmos valores de StatusEnvioEmail na API. */
export enum StatusEnvio {
  Enviando = 1,
  Enviado = 2,
  FalhaTemporaria = 3,
  Falhou = 4,
  Incerto = 5,
  Simulado = 6,
  Ignorado = 7,
  Entregue = 8,
}

/** `dataReferencia` é o dia em Brasília. Os outros campos são instantes em UTC. */
export interface EnvioResumo {
  dataReferencia: string;
  status: StatusEnvio;
  tentativas: number;
  ultimaTentativaEm: string;
  proximaTentativaEm: string | null;
  /** Quando o Brevo aceitou a mensagem. */
  enviadoEm: string | null;
  /** Quando o Brevo confirmou a entrega. */
  entregueEm: string | null;
}

export interface PainelResumo {
  envioLigado: boolean;
  horarioEnvio: string;
  envios: EnvioResumo[];
}

export interface ConfiguracaoNotificacao extends ConfiguracaoNotificacaoAtualizar {
  dataAtualizacao: string;
}
