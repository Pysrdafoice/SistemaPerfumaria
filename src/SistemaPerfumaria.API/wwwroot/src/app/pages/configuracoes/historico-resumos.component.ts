import { DatePipe } from '@angular/common';
import { Component, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';

import { FUSO_BRASILIA } from '../../core/fuso-brasilia';
import { EnvioResumo, PainelResumo, StatusEnvio } from '../../core/models/configuracao-notificacao.model';
import { ConfiguracaoNotificacaoService } from '../../core/services/configuracao-notificacao.service';

const SITUACOES: Record<StatusEnvio, string> = {
  [StatusEnvio.Enviando]: 'Pendente',
  [StatusEnvio.Enviado]: 'Aceito pelo Brevo',
  [StatusEnvio.FalhaTemporaria]: 'Nova tentativa prevista',
  [StatusEnvio.Falhou]: 'Não enviado',
  [StatusEnvio.Incerto]: 'Sem confirmação do provedor',
  [StatusEnvio.Simulado]: 'Simulado',
  [StatusEnvio.Ignorado]: 'Ignorado',
  [StatusEnvio.Entregue]: 'Entregue',
};

/** Acompanhamento dos últimos resumos diários da conta. */
@Component({
  selector: 'app-historico-resumos',
  standalone: true,
  imports: [DatePipe],
  templateUrl: './historico-resumos.component.html',
  styleUrls: ['./configuracoes.component.scss', './historico-resumos.component.scss'],
})
export class HistoricoResumosComponent {
  readonly painel = signal<PainelResumo | null>(null);
  readonly falhou = signal(false);
  readonly fuso = FUSO_BRASILIA;
  readonly situacoes = SITUACOES;
  readonly status = StatusEnvio;

  constructor() {
    inject(ConfiguracaoNotificacaoService)
      .obterPainelResumos()
      .pipe(takeUntilDestroyed())
      .subscribe({ next: (painel) => this.painel.set(painel), error: () => this.falhou.set(true) });
  }

  /** O momento que interessa em cada situação: quando chegou ou saiu, quando tenta de novo ou a última tentativa. */
  instante(envio: EnvioResumo): string {
    return envio.entregueEm ?? envio.enviadoEm ?? envio.proximaTentativaEm ?? envio.ultimaTentativaEm;
  }
}
