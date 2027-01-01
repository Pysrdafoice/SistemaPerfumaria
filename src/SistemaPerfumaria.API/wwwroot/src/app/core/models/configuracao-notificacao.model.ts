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

export interface ConfiguracaoNotificacao extends ConfiguracaoNotificacaoAtualizar {
  dataAtualizacao: string;
}
