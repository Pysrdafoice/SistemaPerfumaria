import { CommonModule } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import { Component, OnInit, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { forkJoin } from 'rxjs';

import { Produto } from '../../core/models/produto.model';
import {
  AjustarEstoque,
  AlertaEstoque,
  MovimentacaoEstoque,
  TipoMovimentacaoEstoque,
} from '../../core/models/estoque.model';
import { EstoqueService } from '../../core/services/estoque.service';
import { ProdutosService } from '../../core/services/produtos.service';

@Component({
  selector: 'app-estoque',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './estoque.component.html',
  styleUrl: './estoque.component.scss',
})
export class EstoqueComponent implements OnInit {
  private readonly estoqueService = inject(EstoqueService);
  private readonly produtosService = inject(ProdutosService);
  private readonly formBuilder = inject(FormBuilder);

  readonly produtos = signal<Produto[]>([]);
  readonly movimentacoes = signal<MovimentacaoEstoque[]>([]);
  readonly alertas = signal<AlertaEstoque[]>([]);
  readonly carregando = signal(false);
  readonly salvando = signal(false);
  readonly mostrarFormulario = signal(false);
  readonly erro = signal('');
  readonly mensagem = signal('');
  readonly tipoFormulario = signal<'entrada' | 'saida' | 'ajuste'>('entrada');
  readonly filtroProduto = signal<number | null>(null);
  readonly filtroTipo = signal<number | null>(null);
  readonly filtroDe = signal('');
  readonly filtroAte = signal('');

  readonly tipos = [
    { valor: TipoMovimentacaoEstoque.Entrada, texto: 'Entrada' },
    { valor: TipoMovimentacaoEstoque.Saida, texto: 'Saída' },
    { valor: TipoMovimentacaoEstoque.Ajuste, texto: 'Ajuste' },
  ];

  readonly formulario = this.formBuilder.nonNullable.group({
    produtoId: [0, [Validators.required, Validators.min(1)]],
    quantidade: [1, [Validators.required, Validators.min(1)]],
    quantidadeContada: [0, [Validators.required, Validators.min(0)]],
    observacao: ['', [Validators.maxLength(300)]],
  });

  readonly totalUnidades = () =>
    this.produtos().reduce(
      (total, produto) => total + produto.quantidadeEstoque,
      0,
    );
  readonly produtosBaixos = () => this.alertas().length;
  readonly produtosSemEstoque = () =>
    this.produtos().filter(
      (produto) => produto.ativo && produto.quantidadeEstoque === 0,
    ).length;

  ngOnInit(): void {
    this.carregarDados();
  }

  carregarDados(): void {
    this.carregando.set(true);
    this.erro.set('');
    forkJoin({
      produtos: this.produtosService.listar(),
      movimentacoes: this.estoqueService.listarMovimentacoes({ limite: 100 }),
      alertas: this.estoqueService.listarAlertas(),
    }).subscribe({
      next: (dados) => {
        this.produtos.set(dados.produtos);
        this.movimentacoes.set(dados.movimentacoes);
        this.alertas.set(dados.alertas);
        this.carregando.set(false);
      },
      error: () => {
        this.erro.set(
          'Não foi possível carregar os dados do estoque. Verifique a conexão com a API.',
        );
        this.carregando.set(false);
      },
    });
  }

  abrirFormulario(
    tipo: 'entrada' | 'saida' | 'ajuste',
    produto?: Produto,
  ): void {
    this.tipoFormulario.set(tipo);
    this.formulario.reset({
      produtoId: produto?.id ?? 0,
      quantidade: 1,
      quantidadeContada: produto?.quantidadeEstoque ?? 0,
      observacao: '',
    });
    this.erro.set('');
    this.mensagem.set('');
    this.mostrarFormulario.set(true);
  }

  fecharFormulario(): void {
    this.mostrarFormulario.set(false);
  }

  salvarMovimentacao(): void {
    if (this.formulario.invalid || this.salvando()) {
      this.formulario.markAllAsTouched();
      return;
    }

    const valores = this.formulario.getRawValue();
    const tipo = this.tipoFormulario();
    const produto = this.produtos().find(
      (item) => item.id === valores.produtoId,
    );
    if (!produto) {
      this.erro.set('Selecione um produto válido.');
      return;
    }

    if (tipo === 'ajuste' && !valores.observacao.trim()) {
      this.erro.set('Informe o motivo do ajuste de estoque.');
      return;
    }

    this.salvando.set(true);
    this.erro.set('');
    const requisicao =
      tipo === 'entrada'
        ? this.estoqueService.registrarEntrada({
            produtoId: valores.produtoId,
            quantidade: valores.quantidade,
            observacao: valores.observacao.trim() || null,
          })
        : tipo === 'saida'
          ? this.estoqueService.registrarSaida({
              produtoId: valores.produtoId,
              quantidade: valores.quantidade,
              observacao: valores.observacao.trim() || null,
            })
          : this.estoqueService.registrarAjuste({
              produtoId: valores.produtoId,
              quantidadeContada: valores.quantidadeContada,
              observacao: valores.observacao.trim(),
            } as AjustarEstoque);

    requisicao.subscribe({
      next: () => {
        this.salvando.set(false);
        this.mostrarFormulario.set(false);
        const rotulo =
          tipo === 'entrada'
            ? 'Entrada'
            : tipo === 'saida'
              ? 'Saída'
              : 'Ajuste';
        this.mensagem.set(`${rotulo} registrada com sucesso.`);
        this.carregarDados();
      },
      error: (erro: HttpErrorResponse) => {
        this.salvando.set(false);
        this.erro.set(this.obterMensagemErro(erro));
      },
    });
  }

  aplicarFiltros(): void {
    this.carregando.set(true);
    this.estoqueService
      .listarMovimentacoes({
        produtoId: this.filtroProduto(),
        tipo: this.filtroTipo() as TipoMovimentacaoEstoque | null,
        de: this.filtroDe() || null,
        ate: this.filtroAte() || null,
        limite: 200,
      })
      .subscribe({
        next: (dados) => {
          this.movimentacoes.set(dados);
          this.carregando.set(false);
        },
        error: () => {
          this.erro.set('Não foi possível aplicar os filtros do histórico.');
          this.carregando.set(false);
        },
      });
  }

  limparFiltros(): void {
    this.filtroProduto.set(null);
    this.filtroTipo.set(null);
    this.filtroDe.set('');
    this.filtroAte.set('');
    this.aplicarFiltros();
  }

  buscarProduto(id: number): Produto | undefined {
    return this.produtos().find((produto) => produto.id === id);
  }

  nomeTipo(tipo: TipoMovimentacaoEstoque): string {
    return (
      this.tipos.find((item) => item.valor === tipo)?.texto ?? 'Movimentação'
    );
  }

  classeTipo(tipo: TipoMovimentacaoEstoque): string {
    return tipo === TipoMovimentacaoEstoque.Entrada
      ? 'entrada'
      : tipo === TipoMovimentacaoEstoque.Saida
        ? 'saida'
        : 'ajuste';
  }

  private obterMensagemErro(erro: HttpErrorResponse): string {
    if (erro.status === 400)
      return (
        erro.error?.detail ||
        erro.error?.title ||
        'Confira os dados informados.'
      );
    if (erro.status === 404) return 'O produto selecionado não foi encontrado.';
    if (erro.status === 401 || erro.status === 403)
      return 'Sua sessão expirou ou você não tem permissão para esta ação.';
    return 'Não foi possível registrar a movimentação. Tente novamente.';
  }
}
