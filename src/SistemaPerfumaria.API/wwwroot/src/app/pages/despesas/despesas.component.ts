import { CommonModule } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import { Component, OnInit, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Despesa, DespesaSalvar } from '../../core/models/despesa.model';
import { DespesasService } from '../../core/services/despesas.service';

@Component({
  selector: 'app-despesas',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './despesas.component.html',
  styleUrl: './despesas.component.scss',
})
export class DespesasComponent implements OnInit {
  private readonly service = inject(DespesasService);

  readonly despesas = signal<Despesa[]>([]);
  readonly carregando = signal(false);
  readonly salvando = signal(false);
  readonly mostrandoFormulario = signal(false);
  readonly despesaEditando = signal<Despesa | null>(null);
  readonly erro = signal('');
  readonly mensagem = signal('');
  readonly busca = signal('');
  readonly dataDe = signal('');
  readonly dataAte = signal('');
  readonly descricao = signal('');
  readonly valor = signal<number | null>(null);
  readonly dataDespesa = signal(this.hoje());
  readonly observacao = signal('');
  readonly hojeISO = this.hoje();

  readonly totalDespesas = () =>
    this.despesas().reduce((total, item) => total + item.valor, 0);
  readonly mediaDespesas = () =>
    this.despesas().length ? this.totalDespesas() / this.despesas().length : 0;

  ngOnInit(): void {
    this.carregar();
  }

  carregar(): void {
    this.carregando.set(true);
    this.erro.set('');
    this.service
      .listar({
        de: this.dataDe(),
        ate: this.dataAte(),
        busca: this.busca(),
        limite: 500,
      })
      .subscribe({
        next: (itens) => {
          this.despesas.set(itens);
          this.carregando.set(false);
        },
        error: (e) => {
          this.erro.set(this.mensagemErro(e));
          this.carregando.set(false);
        },
      });
  }

  aplicarFiltros(): void {
    this.mensagem.set('');
    this.carregar();
  }
  limparFiltros(): void {
    this.busca.set('');
    this.dataDe.set('');
    this.dataAte.set('');
    this.carregar();
  }

  abrirNova(): void {
    this.despesaEditando.set(null);
    this.descricao.set('');
    this.valor.set(null);
    this.dataDespesa.set(this.hoje());
    this.observacao.set('');
    this.erro.set('');
    this.mensagem.set('');
    this.mostrandoFormulario.set(true);
  }

  abrirEdicao(despesa: Despesa): void {
    this.despesaEditando.set(despesa);
    this.descricao.set(despesa.descricao);
    this.valor.set(despesa.valor);
    this.dataDespesa.set(despesa.dataDespesa);
    this.observacao.set(despesa.observacao ?? '');
    this.erro.set('');
    this.mensagem.set('');
    this.mostrandoFormulario.set(true);
  }

  fecharFormulario(): void {
    this.mostrandoFormulario.set(false);
    this.despesaEditando.set(null);
  }

  salvar(): void {
    const descricao = this.descricao().trim();
    const valor = Number(this.valor());
    if (!descricao || descricao.length > 200) {
      this.erro.set('Informe uma descrição de até 200 caracteres.');
      return;
    }
    if (!Number.isFinite(valor) || valor <= 0 || valor > 99999999.99) {
      this.erro.set('Informe um valor maior que zero.');
      return;
    }
    if (!this.dataDespesa() || this.dataDespesa() > this.hoje()) {
      this.erro.set('A data é obrigatória e não pode ser futura.');
      return;
    }
    if (this.observacao().length > 300) {
      this.erro.set('A observação pode ter no máximo 300 caracteres.');
      return;
    }

    const payload: DespesaSalvar = {
      descricao,
      valor: Number(valor.toFixed(2)),
      dataDespesa: this.dataDespesa(),
      observacao: this.observacao().trim() || null,
    };
    this.salvando.set(true);
    this.erro.set('');
    const atual = this.despesaEditando();
    const requisicao = atual
      ? this.service.atualizar(atual.id, payload)
      : this.service.criar(payload);
    requisicao.subscribe({
      next: () => {
        this.salvando.set(false);
        this.fecharFormulario();
        this.mensagem.set(
          atual
            ? 'Despesa atualizada com sucesso.'
            : 'Despesa registrada com sucesso.',
        );
        this.carregar();
      },
      error: (e) => {
        this.salvando.set(false);
        this.erro.set(this.mensagemErro(e));
      },
    });
  }

  excluir(despesa: Despesa): void {
    if (
      !confirm(
        `Deseja excluir a despesa "${despesa.descricao}"? Essa ação será registrada na auditoria.`,
      )
    )
      return;
    this.erro.set('');
    this.mensagem.set('');
    this.service.excluir(despesa.id).subscribe({
      next: () => {
        this.mensagem.set('Despesa excluída.');
        this.carregar();
      },
      error: (e) => this.erro.set(this.mensagemErro(e)),
    });
  }

  formatarData(data: string): string {
    if (!data) return '—';
    const [ano, mes, dia] = data.substring(0, 10).split('-');
    return `${dia}/${mes}/${ano}`;
  }

  private hoje(): string {
    const agora = new Date();
    const local = new Date(agora.getTime() - agora.getTimezoneOffset() * 60000);
    return local.toISOString().slice(0, 10);
  }

  private mensagemErro(erro: unknown): string {
    if (erro instanceof HttpErrorResponse) {
      const detalhe =
        erro.error?.detail ?? erro.error?.message ?? erro.error?.title;
      if (typeof detalhe === 'string') return detalhe;
      if (erro.status === 0)
        return 'Não foi possível conectar à API. Verifique se o backend está em execução.';
      if (erro.status === 401) return 'Sua sessão expirou. Entre novamente.';
      if (erro.status === 403)
        return 'Você não tem permissão para realizar esta operação.';
      return 'Não foi possível concluir a operação. Confira os dados e tente novamente.';
    }
    return 'Ocorreu um erro inesperado.';
  }
}
