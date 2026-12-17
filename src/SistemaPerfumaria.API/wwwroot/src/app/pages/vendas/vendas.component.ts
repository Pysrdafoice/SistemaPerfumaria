import { CommonModule } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import { Component, OnInit, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { forkJoin } from 'rxjs';
import { Cliente } from '../../core/models/cliente.model';
import { Produto } from '../../core/models/produto.model';
import {
  DecisaoCreditoFiado,
  FormaPagamento,
  SituacaoVenda,
  TipoVenda,
  Venda,
  VendaCriar,
  VendaResumo,
} from '../../core/models/venda.model';
import { ClientesService } from '../../core/services/clientes.service';
import { ProdutosService } from '../../core/services/produtos.service';
import { VendasService } from '../../core/services/vendas.service';

interface ItemCarrinho {
  produto: Produto;
  quantidade: number;
}

@Component({
  selector: 'app-vendas',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './vendas.component.html',
  styleUrl: './vendas.component.scss',
})
export class VendasComponent implements OnInit {
  private readonly vendasService = inject(VendasService);
  private readonly clientesService = inject(ClientesService);
  private readonly produtosService = inject(ProdutosService);

  readonly vendas = signal<VendaResumo[]>([]);
  readonly clientes = signal<Cliente[]>([]);
  readonly produtos = signal<Produto[]>([]);
  readonly carrinho = signal<ItemCarrinho[]>([]);
  readonly vendaSelecionada = signal<Venda | null>(null);
  readonly carregando = signal(false);
  readonly salvando = signal(false);
  readonly mostrarFormulario = signal(false);
  readonly erro = signal('');
  readonly mensagem = signal('');
  readonly filtroTipo = signal<number | null>(null);
  readonly filtroSituacao = signal<number | null>(null);
  readonly filtroDe = signal('');
  readonly filtroAte = signal('');
  readonly tipo = signal<TipoVenda>(TipoVenda.AVista);
  readonly clienteId = signal<number | null>(null);
  readonly produtoId = signal<number | null>(null);
  readonly quantidade = signal(1);
  readonly formaPagamento = signal<FormaPagamento>(FormaPagamento.Pix);
  readonly quantidadeParcelas = signal(1);
  readonly primeiroVencimento = signal(this.dataHoje());
  readonly possuiAtraso = signal(false);
  readonly decisaoCredito = signal<DecisaoCreditoFiado | null>(null);
  readonly justificativaCredito = signal('');
  readonly motivoCancelamento = signal('');
  readonly hoje = this.dataHoje();

  readonly formasPagamento = [
    { id: FormaPagamento.Dinheiro, nome: 'Dinheiro' },
    { id: FormaPagamento.Pix, nome: 'Pix' },
    { id: FormaPagamento.CartaoDebito, nome: 'Cartão de débito' },
    { id: FormaPagamento.CartaoCredito, nome: 'Cartão de crédito' },
  ];

  ngOnInit(): void {
    this.carregar();
  }

  carregar(): void {
    this.carregando.set(true);
    this.erro.set('');
    forkJoin({
      vendas: this.vendasService.listar({
        tipo: this.filtroTipo(),
        situacao: this.filtroSituacao(),
        de: this.filtroDe(),
        ate: this.filtroAte(),
      }),
      clientes: this.clientesService.listar(),
      produtos: this.produtosService.listar(),
    }).subscribe({
      next: (r) => {
        this.vendas.set(r.vendas);
        this.clientes.set(r.clientes.filter((c) => c.ativo));
        this.produtos.set(r.produtos.filter((p) => p.ativo));
        this.carregando.set(false);
      },
      error: (e: HttpErrorResponse) => {
        this.erro.set(this.mensagemErro(e));
        this.carregando.set(false);
      },
    });
  }

  abrirNovaVenda(): void {
    this.carrinho.set([]);
    this.tipo.set(TipoVenda.AVista);
    this.clienteId.set(null);
    this.produtoId.set(null);
    this.quantidade.set(1);
    this.formaPagamento.set(FormaPagamento.Pix);
    this.quantidadeParcelas.set(1);
    this.primeiroVencimento.set(this.dataHoje());
    this.possuiAtraso.set(false);
    this.decisaoCredito.set(null);
    this.justificativaCredito.set('');
    this.erro.set('');
    this.mostrarFormulario.set(true);
  }

  fecharFormulario(): void {
    this.mostrarFormulario.set(false);
  }

  alterarTipo(valor: string): void {
    this.tipo.set(Number(valor) as TipoVenda);
    this.verificarCredito();
  }
  alterarFormaPagamento(valor: string): void {
    this.formaPagamento.set(Number(valor) as FormaPagamento);
  }
  alterarDecisaoCredito(valor: string): void {
    this.decisaoCredito.set(
      valor ? (Number(valor) as DecisaoCreditoFiado) : null,
    );
  }
  alterarCliente(valor: string): void {
    this.clienteId.set(valor ? Number(valor) : null);
    this.verificarCredito();
  }

  verificarCredito(): void {
    this.erro.set('');
    this.possuiAtraso.set(false);
    this.decisaoCredito.set(null);
    this.justificativaCredito.set('');
    const clienteId = this.clienteId();
    if (this.tipo() !== TipoVenda.Fiado || !clienteId) return;
    const cliente = this.clientes().find((c) => c.id === clienteId);
    if (cliente?.nivel === 3) {
      this.erro.set(
        'Cliente nível 3 não pode comprar fiado. Selecione venda à vista.',
      );
      return;
    }
    this.vendasService.listarParcelasVencidas(clienteId).subscribe({
      next: (parcelas) => {
        this.possuiAtraso.set(parcelas.some((p) => p.emAtraso && p.saldo > 0));
      },
      error: () =>
        this.erro.set(
          'Não foi possível verificar as parcelas em atraso do cliente.',
        ),
    });
  }

  adicionarItem(): void {
    const id = this.produtoId();
    const qtd = Math.floor(Number(this.quantidade()));
    const produto = this.produtos().find((p) => p.id === id);
    if (!produto) {
      this.erro.set('Selecione um produto.');
      return;
    }
    if (!Number.isInteger(qtd) || qtd < 1) {
      this.erro.set('Informe uma quantidade válida.');
      return;
    }
    const atual =
      this.carrinho().find((i) => i.produto.id === id)?.quantidade ?? 0;
    if (atual + qtd > produto.quantidadeEstoque) {
      this.erro.set(
        `Estoque insuficiente. Disponível: ${produto.quantidadeEstoque - atual}.`,
      );
      return;
    }
    const existente = this.carrinho().find((i) => i.produto.id === id);
    this.carrinho.set(
      existente
        ? this.carrinho().map((i) =>
            i.produto.id === id ? { ...i, quantidade: i.quantidade + qtd } : i,
          )
        : [...this.carrinho(), { produto, quantidade: qtd }],
    );
    this.produtoId.set(null);
    this.quantidade.set(1);
    this.erro.set('');
  }

  removerItem(produtoId: number): void {
    this.carrinho.set(
      this.carrinho().filter((i) => i.produto.id !== produtoId),
    );
  }
  totalItem(item: ItemCarrinho): number {
    const precoCentavos = Math.round(item.produto.precoVenda * 100);
    return (precoCentavos * item.quantidade) / 100;
  }

  total(): number {
    const totalCentavos = this.carrinho().reduce(
      (soma, item) => soma + Math.round(item.produto.precoVenda * 100) * item.quantidade,
      0,
    );
    return totalCentavos / 100;
  }

  salvarVenda(): void {
    if (this.salvando()) return;
    if (!this.carrinho().length) {
      this.erro.set('Adicione pelo menos um produto à venda.');
      return;
    }
    if (this.tipo() === TipoVenda.Fiado && !this.clienteId()) {
      this.erro.set('Selecione o cliente para registrar uma venda fiado.');
      return;
    }
    if (
      this.tipo() === TipoVenda.Fiado &&
      this.clientes().find((c) => c.id === this.clienteId())?.nivel === 3
    ) {
      this.erro.set(
        'Cliente de nível 3 não pode comprar fiado. A venda à vista continua disponível.',
      );
      return;
    }
    if (
      this.tipo() === TipoVenda.Fiado &&
      this.possuiAtraso() &&
      this.decisaoCredito() === DecisaoCreditoFiado.Negar
    ) {
      this.erro.set(
        'Venda fiado negada. Altere para venda à vista se desejar continuar.',
      );
      return;
    }
    if (
      this.tipo() === TipoVenda.Fiado &&
      this.possuiAtraso() &&
      (!this.decisaoCredito() ||
        (this.decisaoCredito() === DecisaoCreditoFiado.Autorizar &&
          !this.justificativaCredito().trim()))
    ) {
      this.erro.set(
        'O cliente possui parcelas vencidas. Escolha uma decisão e, se autorizar, informe a justificativa.',
      );
      return;
    }
    if (
      this.tipo() === TipoVenda.Fiado &&
      this.primeiroVencimento() < this.dataHoje()
    ) {
      this.erro.set('O primeiro vencimento não pode ser anterior a hoje.');
      return;
    }
    const payload: VendaCriar = {
      chaveIdempotencia: crypto.randomUUID(),
      clienteId: this.clienteId(),
      tipo: this.tipo(),
      formaPagamento:
        this.tipo() === TipoVenda.AVista ? this.formaPagamento() : null,
      quantidadeParcelas:
        this.tipo() === TipoVenda.Fiado
          ? Number(this.quantidadeParcelas())
          : null,
      dataPrimeiroVencimento:
        this.tipo() === TipoVenda.Fiado ? this.primeiroVencimento() : null,
      decisaoCredito: this.possuiAtraso() ? this.decisaoCredito() : null,
      justificativaCredito:
        this.possuiAtraso() &&
        this.decisaoCredito() === DecisaoCreditoFiado.Autorizar
          ? this.justificativaCredito().trim()
          : null,
      itens: this.carrinho().map((i) => ({
        produtoId: i.produto.id,
        quantidade: i.quantidade,
      })),
    };
    this.salvando.set(true);
    this.erro.set('');
    this.vendasService.criar(payload).subscribe({
      next: () => {
        this.salvando.set(false);
        this.mostrarFormulario.set(false);
        this.mensagem.set(
          'Venda registrada. O estoque foi atualizado pela API.',
        );
        this.carregar();
      },
      error: (e: HttpErrorResponse) => {
        this.salvando.set(false);
        this.erro.set(this.mensagemErro(e));
      },
    });
  }

  abrirDetalhes(venda: VendaResumo): void {
    this.vendasService.obter(venda.id).subscribe({
      next: (v) => this.vendaSelecionada.set(v),
      error: (e) => this.erro.set(this.mensagemErro(e)),
    });
  }
  fecharDetalhes(): void {
    this.vendaSelecionada.set(null);
  }

  cancelarVenda(venda: Venda): void {
    const motivo = this.motivoCancelamento().trim();
    if (!motivo) {
      this.erro.set('Informe o motivo antes de cancelar.');
      return;
    }
    if (
      !window.confirm(
        `Cancelar a venda #${venda.id}? O estoque será devolvido automaticamente.`,
      )
    )
      return;
    this.vendasService.cancelar(venda.id, motivo).subscribe({
      next: () => {
        this.vendaSelecionada.set(null);
        this.motivoCancelamento.set('');
        this.mensagem.set('Venda cancelada e estoque devolvido.');
        this.carregar();
      },
      error: (e) => this.erro.set(this.mensagemErro(e)),
    });
  }

  nomeTipo(tipo: TipoVenda): string {
    return tipo === TipoVenda.AVista ? 'À vista' : 'Fiado';
  }
  nomeSituacao(s: SituacaoVenda): string {
    return s === SituacaoVenda.Paga
      ? 'Paga'
      : s === SituacaoVenda.Cancelada
        ? 'Cancelada'
        : 'Em aberto';
  }
  nomeForma(f: FormaPagamento): string {
    return this.formasPagamento.find((x) => x.id === f)?.nome ?? '—';
  }
  formatarData(data: string): string {
    const iso = /^(\d{4})-(\d{2})-(\d{2})/.exec(data);
    return iso ? `${iso[3]}/${iso[2]}/${iso[1]}` : data;
  }
  private dataHoje(): string {
    const d = new Date();
    return `${d.getFullYear()}-${String(d.getMonth() + 1).padStart(2, '0')}-${String(d.getDate()).padStart(2, '0')}`;
  }
  private mensagemErro(e: HttpErrorResponse): string {
    const detalhe = e.error?.detail ?? e.error?.message ?? e.error?.title;
    return typeof detalhe === 'string'
      ? detalhe
      : 'Não foi possível concluir a operação. Verifique os dados e tente novamente.';
  }
}
