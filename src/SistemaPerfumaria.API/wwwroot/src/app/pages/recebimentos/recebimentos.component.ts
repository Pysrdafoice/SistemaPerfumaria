import { CommonModule } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import { Component, OnInit, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { forkJoin } from 'rxjs';
import { Cliente } from '../../core/models/cliente.model';
import {
  ContaReceber,
  FormaPagamentoRecebimento,
  PagamentoCriar,
  ParcelaReceber,
  SituacaoParcela,
} from '../../core/models/recebimento.model';
import { ClientesService } from '../../core/services/clientes.service';
import { RecebimentosService } from '../../core/services/recebimentos.service';

@Component({
  selector: 'app-recebimentos',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './recebimentos.component.html',
  styleUrl: './recebimentos.component.scss',
})
export class RecebimentosComponent implements OnInit {
  private readonly service = inject(RecebimentosService);
  private readonly clientesService = inject(ClientesService);

  readonly contas = signal<ContaReceber[]>([]);
  readonly clientes = signal<Cliente[]>([]);
  readonly parcelaSelecionada = signal<ParcelaReceber | null>(null);
  readonly clienteNomeSelecionado = signal<string | null>(null);
  readonly carregando = signal(false);
  readonly salvando = signal(false);
  readonly mostrarPagamento = signal(false);
  readonly erro = signal('');
  readonly mensagem = signal('');
  readonly filtroCliente = signal<number | null>(null);
  readonly filtroSituacao = signal<number | null>(null);
  readonly somenteVencidas = signal(false);
  readonly vencimentoDe = signal('');
  readonly vencimentoAte = signal('');
  readonly valorPagamento = signal<number | null>(null);
  readonly formaPagamento = signal<FormaPagamentoRecebimento>(
    FormaPagamentoRecebimento.Pix,
  );
  readonly dataPagamento = signal(this.hoje());
  readonly hojeISO = this.hoje();

  readonly formas = [
    { id: FormaPagamentoRecebimento.Dinheiro, nome: 'Dinheiro' },
    { id: FormaPagamentoRecebimento.Pix, nome: 'Pix' },
    { id: FormaPagamentoRecebimento.CartaoDebito, nome: 'Cartão de débito' },
    { id: FormaPagamentoRecebimento.CartaoCredito, nome: 'Cartão de crédito' },
  ];

  readonly totalPendente = () =>
    this.contas()
      .filter(
        (c) =>
          c.situacao === SituacaoParcela.Pendente ||
          c.situacao === SituacaoParcela.ParcialmentePaga,
      )
      .reduce((s, c) => s + c.saldo, 0);
  readonly totalAtrasado = () =>
    this.contas()
      .filter((c) => c.emAtraso)
      .reduce((s, c) => s + c.saldo, 0);
  readonly quantidadeAtrasadas = () =>
    this.contas().filter((c) => c.emAtraso).length;
  readonly totalRecebido = () =>
    this.contas().reduce((s, c) => s + c.valorPago, 0);

  ngOnInit(): void {
    this.carregar();
  }

  carregar(): void {
    this.carregando.set(true);
    this.erro.set('');
    forkJoin({
      contas: this.service.listar({
        clienteId: this.filtroCliente(),
        situacao: this.filtroSituacao(),
        somenteVencidas: this.somenteVencidas(),
        de: this.vencimentoDe(),
        ate: this.vencimentoAte(),
        limite: 500,
      }),
      clientes: this.clientesService.listar(),
    }).subscribe({
      next: (r) => {
        this.contas.set(r.contas);
        this.clientes.set(r.clientes);
        this.carregando.set(false);
      },
      error: (e) => {
        this.erro.set(this.mensagemErro(e));
        this.carregando.set(false);
      },
    });
  }

  aplicarFiltros(): void {
    this.carregar();
  }
  limparFiltros(): void {
    this.filtroCliente.set(null);
    this.filtroSituacao.set(null);
    this.somenteVencidas.set(false);
    this.vencimentoDe.set('');
    this.vencimentoAte.set('');
    this.carregar();
  }

  abrirPagamento(conta: ContaReceber): void {
    this.erro.set('');
    this.mensagem.set('');
    this.valorPagamento.set(conta.saldo);
    this.formaPagamento.set(FormaPagamentoRecebimento.Pix);
    this.dataPagamento.set(this.hojeISO);
    this.service.obter(conta.parcelaId).subscribe({
      next: (parcela) => {
        this.parcelaSelecionada.set(parcela);
        this.clienteNomeSelecionado.set(conta.clienteNome);
        this.mostrarPagamento.set(true);
      },
      error: (e) => this.erro.set(this.mensagemErro(e)),
    });
  }

  fecharPagamento(): void {
    this.mostrarPagamento.set(false);
    this.parcelaSelecionada.set(null);
    this.clienteNomeSelecionado.set(null);
  }

  registrarPagamento(): void {
    const parcela = this.parcelaSelecionada();
    const valor = Number(this.valorPagamento());
    if (!parcela || this.salvando()) return;
    if (!Number.isFinite(valor) || valor <= 0 || valor > parcela.saldo) {
      this.erro.set(
        `Informe um valor maior que zero e até ${this.moeda(parcela.saldo)}.`,
      );
      return;
    }
    if (!this.dataPagamento() || this.dataPagamento() > this.hojeISO) {
      this.erro.set('A data do pagamento é obrigatória e não pode ser futura.');
      return;
    }
    const payload: PagamentoCriar = {
      chaveIdempotencia: crypto.randomUUID(),
      valor: Number(valor.toFixed(2)),
      formaPagamento: this.formaPagamento(),
      dataPagamento: this.dataPagamento(),
    };
    this.salvando.set(true);
    this.erro.set('');
    this.service.registrarPagamento(parcela.id, payload).subscribe({
      next: (atualizada) => {
        this.salvando.set(false);
        this.fecharPagamento();
        this.mensagem.set(
          atualizada.situacao === SituacaoParcela.Paga
            ? 'Pagamento registrado. Parcela quitada.'
            : 'Pagamento parcial registrado com sucesso.',
        );
        this.carregar();
      },
      error: (e) => {
        this.salvando.set(false);
        this.erro.set(this.mensagemErro(e));
      },
    });
  }

  nomeSituacao(situacao: number): string {
    return (
      (
        { 1: 'Pendente', 2: 'Parcial', 3: 'Paga', 4: 'Cancelada' } as Record<
          number,
          string
        >
      )[situacao] ?? '—'
    );
  }
  nomeForma(forma: number): string {
    return this.formas.find((f) => f.id === forma)?.nome ?? '—';
  }
  classeSituacao(conta: ContaReceber): string {
    if (conta.emAtraso) return 'overdue';
    return conta.situacao === SituacaoParcela.Paga
      ? 'paid'
      : conta.situacao === SituacaoParcela.Cancelada
        ? 'cancelled'
        : 'pending';
  }
  formatarData(data: string): string {
    return new Date(`${data}T12:00:00`).toLocaleDateString('pt-BR');
  }
  moeda(valor: number): string {
    return valor.toLocaleString('pt-BR', {
      style: 'currency',
      currency: 'BRL',
    });
  }

  private hoje(): string {
    const agora = new Date();
    const local = new Date(agora.getTime() - agora.getTimezoneOffset() * 60000);
    return local.toISOString().slice(0, 10);
  }
  private mensagemErro(erro: HttpErrorResponse): string {
    const corpo = erro.error;
    if (typeof corpo === 'string' && corpo.trim()) return corpo;
    if (corpo?.detail) return corpo.detail;
    if (corpo?.message) return corpo.message;
    if (corpo?.title) return corpo.title;
    if (erro.status === 0) return 'Não foi possível conectar à API.';
    if (erro.status === 401) return 'Sua sessão expirou. Entre novamente.';
    return 'Não foi possível concluir a operação. Verifique os dados e tente novamente.';
  }
}
