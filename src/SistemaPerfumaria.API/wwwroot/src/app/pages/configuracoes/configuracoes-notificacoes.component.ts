import { HttpErrorResponse } from '@angular/common/http';
import { Component, DestroyRef, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { finalize, Observable } from 'rxjs';

import { obterMensagemErroApi } from '../../core/http/api-error-message';
import {
  ConfiguracaoNotificacao,
  ConfiguracaoNotificacaoAtualizar,
} from '../../core/models/configuracao-notificacao.model';
import { ConfiguracaoNotificacaoService } from '../../core/services/configuracao-notificacao.service';
import { HistoricoResumosComponent } from './historico-resumos.component';

const ANTECEDENCIA_MAXIMA = 30;

type CampoDias = 'diasAntecedenciaBoletos' | 'diasAntecedenciaContasReceber';

interface OpcaoDeAviso {
  campo: Exclude<keyof ConfiguracaoNotificacaoAtualizar, CampoDias>;
  titulo: string;
  descricao: string;
  dias?: CampoDias;
}

@Component({
  selector: 'app-configuracoes-notificacoes',
  standalone: true,
  imports: [ReactiveFormsModule, RouterLink, HistoricoResumosComponent],
  templateUrl: './configuracoes-notificacoes.component.html',
  // Cabeçalho, cartões, avisos e rodapé são os mesmos da tela de Configurações.
  styleUrls: ['./configuracoes.component.scss', './configuracoes-notificacoes.component.scss'],
})
export class ConfiguracoesNotificacoesComponent {
  private readonly service = inject(ConfiguracaoNotificacaoService);
  private readonly destroyRef = inject(DestroyRef);
  private readonly formBuilder = inject(FormBuilder);

  readonly carregando = signal(false);
  readonly carregado = signal(false);
  readonly processando = signal<'salvar' | 'restaurar' | null>(null);
  readonly erro = signal('');
  readonly mensagem = signal('');

  readonly antecedencias = Array.from({ length: ANTECEDENCIA_MAXIMA + 1 }, (_, dias) => ({
    dias,
    texto: dias === 0 ? 'Somente no dia' : dias === 1 ? '1 dia antes' : `${dias} dias antes`,
  }));

  readonly grupos: { titulo: string; descricao: string; opcoes: OpcaoDeAviso[] }[] = [
    {
      titulo: 'Financeiro',
      descricao: 'Boletos dos fornecedores e pagamentos dos clientes.',
      opcoes: [
        {
          campo: 'notificarBoletos',
          titulo: 'Boletos a vencer',
          descricao: 'Lembra antes do vencimento de cada boleto.',
          dias: 'diasAntecedenciaBoletos',
        },
        {
          campo: 'notificarBoletosVencidos',
          titulo: 'Boletos vencidos',
          descricao: 'Avisa quando um boleto passa do vencimento sem ser pago.',
        },
        {
          campo: 'notificarContasReceber',
          titulo: 'Pagamentos de clientes',
          descricao: 'Lembra antes da data combinada com o cliente.',
          dias: 'diasAntecedenciaContasReceber',
        },
        {
          campo: 'notificarPagamentosAtrasados',
          titulo: 'Pagamentos atrasados',
          descricao: 'Avisa quando um cliente passa da data sem pagar.',
        },
      ],
    },
    {
      titulo: 'Estoque',
      descricao: 'Produtos que precisam de reposição.',
      opcoes: [
        {
          campo: 'notificarEstoqueBaixo',
          titulo: 'Estoque baixo',
          descricao: 'Avisa quando restam poucas unidades de um produto.',
        },
        {
          campo: 'notificarProdutosEsgotados',
          titulo: 'Produtos esgotados',
          descricao: 'Avisa quando um produto acaba.',
        },
      ],
    },
    {
      titulo: 'Clientes',
      descricao: 'Datas importantes de quem compra com você.',
      opcoes: [
        {
          campo: 'notificarAniversarios',
          titulo: 'Aniversariantes',
          descricao: 'Lembra no dia do aniversário do cliente.',
        },
      ],
    },
    {
      titulo: 'E-mail',
      descricao: 'Enviado para o e-mail da sua conta.',
      opcoes: [
        {
          campo: 'receberResumoEmail',
          titulo: 'Resumo diário por e-mail',
          descricao: 'Um e-mail por dia com os avisos ligados acima, só quando houver algum.',
        },
      ],
    },
  ];

  private readonly validarDias = [
    Validators.required,
    Validators.min(0),
    Validators.max(ANTECEDENCIA_MAXIMA),
  ];

  // Os valores da tela vêm sempre da API. Estes só existem até a resposta chegar.
  readonly formulario = this.formBuilder.nonNullable.group({
    notificarBoletos: true,
    diasAntecedenciaBoletos: [3, this.validarDias],
    notificarBoletosVencidos: true,
    notificarContasReceber: true,
    diasAntecedenciaContasReceber: [3, this.validarDias],
    notificarPagamentosAtrasados: true,
    notificarEstoqueBaixo: true,
    notificarProdutosEsgotados: true,
    notificarAniversarios: true,
    receberResumoEmail: true,
  });

  constructor() {
    this.formulario.valueChanges
      .pipe(takeUntilDestroyed())
      .subscribe(() => this.mensagem.set(''));
    this.carregar();
  }

  carregar(): void {
    if (this.carregando()) return;

    this.carregando.set(true);
    this.erro.set('');
    this.service
      .obterConfiguracoes()
      .pipe(
        finalize(() => this.carregando.set(false)),
        takeUntilDestroyed(this.destroyRef),
      )
      .subscribe({
        next: (configuracao) => {
          this.preencher(configuracao);
          this.carregado.set(true);
        },
        error: (erro: HttpErrorResponse) =>
          this.erro.set(
            this.mensagemErro(erro, 'Não foi possível carregar as configurações. Tente novamente.'),
          ),
      });
  }

  salvar(): void {
    if (this.formulario.invalid) {
      this.erro.set(`A antecedência deve ficar entre 0 e ${ANTECEDENCIA_MAXIMA} dias.`);
      return;
    }

    this.enviar(
      'salvar',
      () => this.service.atualizarConfiguracoes(this.formulario.getRawValue()),
      'Configurações salvas. Elas valem a partir da próxima verificação automática.',
    );
  }

  restaurar(): void {
    if (this.processando()) return;
    if (
      !window.confirm(
        'Deseja restaurar o padrão? Todos os avisos voltam a ficar ligados, com 3 dias de antecedência.',
      )
    )
      return;

    this.enviar(
      'restaurar',
      () => this.service.restaurarPadrao(),
      'Configurações padrão restauradas. Elas valem a partir da próxima verificação automática.',
    );
  }

  private enviar(
    acao: 'salvar' | 'restaurar',
    requisicao: () => Observable<ConfiguracaoNotificacao>,
    sucesso: string,
  ): void {
    if (this.processando()) return;

    this.processando.set(acao);
    this.erro.set('');
    this.mensagem.set('');
    // Sem cancelar ao sair da tela: a gravação pedida deve terminar.
    requisicao()
      .pipe(finalize(() => this.processando.set(null)))
      .subscribe({
        next: (configuracao) => {
          this.preencher(configuracao);
          this.mensagem.set(sucesso);
        },
        error: (erro: HttpErrorResponse) =>
          this.erro.set(
            this.mensagemErro(erro, 'Não foi possível salvar as configurações. Tente novamente.'),
          ),
      });
  }

  private preencher({ dataAtualizacao, ...preferencias }: ConfiguracaoNotificacao): void {
    this.formulario.reset(preferencias);
  }

  private mensagemErro(erro: HttpErrorResponse, alternativa: string): string {
    if (erro.status === 0) return 'Não foi possível conectar à API. Verifique sua conexão.';
    if (erro.status === 403) return 'Você não tem permissão para alterar estas configurações.';
    return erro.status === 400 ? obterMensagemErroApi(erro, alternativa) : alternativa;
  }
}
