import { CommonModule } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import { Component, OnInit, inject, signal } from '@angular/core';
import {
  AbstractControl,
  FormBuilder,
  ReactiveFormsModule,
  ValidationErrors,
  Validators,
} from '@angular/forms';
import { forkJoin } from 'rxjs';

import {
  Categoria,
  Marca,
  Produto,
  ProdutoSalvar,
  UnidadeMedida,
} from '../../core/models/produto.model';
import { obterMensagemErroApi } from '../../core/http/api-error-message';
import { ImagemAutenticadaDirective } from '../../core/http/imagem-autenticada.directive';
import { ImagensService } from '../../core/services/imagens.service';
import { CatalogosService } from '../../core/services/catalogos.service';
import { ProdutosService } from '../../core/services/produtos.service';
import { CampoImagemComponent } from '../../shared/campo-imagem/campo-imagem.component';

function validarDuasCasas(control: AbstractControl): ValidationErrors | null {
  const valor = control.value;
  if (valor === null || valor === '') return null;

  const numero = Number(valor);
  return Number.isFinite(numero) && Math.abs(numero * 100 - Math.round(numero * 100)) < 1e-7
    ? null
    : { casasDecimais: true };
}

function validarInteiro(control: AbstractControl): ValidationErrors | null {
  const valor = control.value;
  return valor === null || valor === '' || Number.isInteger(Number(valor))
    ? null
    : { inteiro: true };
}

@Component({
  selector: 'app-produtos',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, CampoImagemComponent, ImagemAutenticadaDirective],
  templateUrl: './produtos.component.html',
  styleUrl: './produtos.component.scss',
})
export class ProdutosComponent implements OnInit {
  private readonly produtosService = inject(ProdutosService);
  private readonly catalogosService = inject(CatalogosService);
  private readonly formBuilder = inject(FormBuilder);

  readonly produtos = signal<Produto[]>([]);
  readonly categorias = signal<Categoria[]>([]);
  readonly marcas = signal<Marca[]>([]);
  readonly carregando = signal(false);
  readonly salvando = signal(false);
  readonly mostrarFormulario = signal(false);
  readonly erro = signal('');
  readonly mensagem = signal('');
  readonly termoBusca = signal('');
  readonly filtroCategoria = signal<number | null>(null);
  readonly filtroMarca = signal<number | null>(null);
  readonly produtoEmEdicao = signal<Produto | null>(null);

  readonly unidades = [
    { valor: UnidadeMedida.Unidade, texto: 'Unidade' },
    { valor: UnidadeMedida.Mililitro, texto: 'Mililitro (ml)' },
    { valor: UnidadeMedida.Litro, texto: 'Litro (L)' },
    { valor: UnidadeMedida.Grama, texto: 'Grama (g)' },
    { valor: UnidadeMedida.Quilograma, texto: 'Quilograma (kg)' },
  ];

  readonly formulario = this.formBuilder.nonNullable.group({
    nome: ['', [Validators.required, Validators.maxLength(150)]],
    descricao: ['', [Validators.maxLength(500)]],
    codigoCatalogo: ['', [Validators.maxLength(5)]],
    categoriaId: [0],
    marcaId: [0],
    medida: [0, [Validators.min(0), Validators.max(9999999.999)]],
    unidade: [0],
    precoCusto: [
      0,
      [
        Validators.required,
        Validators.min(0),
        Validators.max(99999999.99),
        validarDuasCasas,
      ],
    ],
    precoVenda: [
      0,
      [
        Validators.required,
        Validators.min(0),
        Validators.max(99999999.99),
        validarDuasCasas,
      ],
    ],
    quantidadeInicial: [0, [Validators.required, Validators.min(0), validarInteiro]],
    quantidadeDesejadaEstoque: [0, [Validators.required, Validators.min(0), validarInteiro]],
    ativo: [true],
  });

  /**
   * Custo e lucro calculados pelo desconto de revendedora da marca escolhida, tomando o preço de
   * venda como preço de revista. É só uma sugestão: o custo real vem do pedido de compra.
   */
  sugestaoCusto(): { desconto: number; custo: number; lucro: number } | null {
    const { marcaId, precoVenda } = this.formulario.getRawValue();
    const desconto = this.marcas().find((marca) => marca.id === marcaId)?.percentualDesconto;

    if (!desconto || !(precoVenda > 0)) {
      return null;
    }

    const custo = Math.round(precoVenda * (100 - desconto)) / 100;
    return { desconto, custo, lucro: Math.round((precoVenda - custo) * 100) / 100 };
  }

  usarCustoSugerido(): void {
    const sugestao = this.sugestaoCusto();
    if (sugestao) {
      this.formulario.controls.precoCusto.setValue(sugestao.custo);
      this.formulario.controls.precoCusto.markAsDirty();
    }
  }

  ngOnInit(): void {
    this.carregarDadosIniciais();
  }

  carregarDadosIniciais(): void {
    this.carregando.set(true);
    this.erro.set('');

    forkJoin({
      produtos: this.produtosService.listar(),
      categorias: this.catalogosService.listarCategorias(),
      marcas: this.catalogosService.listarMarcas(),
    }).subscribe({
      next: (resultado) => {
        this.produtos.set(resultado.produtos);
        this.categorias.set(resultado.categorias);
        this.marcas.set(resultado.marcas);
        this.carregando.set(false);
      },
      error: () => {
        this.erro.set(
          'Não foi possível carregar os produtos e suas categorias. Verifique a conexão com a API.',
        );
        this.carregando.set(false);
      },
    });
  }

  carregarProdutos(): void {
    this.carregando.set(true);
    this.erro.set('');

    this.produtosService
      .listar(this.termoBusca(), this.filtroCategoria(), this.filtroMarca())
      .subscribe({
        next: (produtos) => {
          this.produtos.set(produtos);
          this.carregando.set(false);
        },
        error: () => {
          this.erro.set(
            'Não foi possível carregar os produtos. Tente novamente.',
          );
          this.carregando.set(false);
        },
      });
  }

  pesquisar(termo: string): void {
    this.termoBusca.set(termo);
    this.carregarProdutos();
  }

  filtrarCategoria(valor: string): void {
    this.filtroCategoria.set(valor ? Number(valor) : null);
    this.carregarProdutos();
  }

  filtrarMarca(valor: string): void {
    this.filtroMarca.set(valor ? Number(valor) : null);
    this.carregarProdutos();
  }

  private readonly imagens = inject(ImagensService);

  // Foto escolhida no formulário. Só é enviada depois que o produto é salvo.
  fotoNova: Blob | null = null;
  removerFoto = false;

  urlFoto(produto: Produto): string | null {
    return this.imagens.url('produto', produto.id, produto.imagemVersao);
  }

  novoProduto(): void {
    this.fotoNova = null;
    this.removerFoto = false;
    this.produtoEmEdicao.set(null);
    this.formulario.reset(this.valoresIniciais());
    this.limparMensagens();
    this.mostrarFormulario.set(true);
  }

  editarProduto(produto: Produto): void {
    this.fotoNova = null;
    this.removerFoto = false;
    this.produtoEmEdicao.set(produto);
    this.formulario.reset({
      nome: produto.nome,
      descricao: produto.descricao ?? '',
      codigoCatalogo: produto.codigoCatalogo ?? '',
      categoriaId: produto.categoriaId ?? 0,
      marcaId: produto.marcaId ?? 0,
      medida: produto.medida ?? 0,
      unidade: produto.unidade ?? 0,
      precoCusto: produto.precoCusto,
      precoVenda: produto.precoVenda,
      quantidadeInicial: 0,
      quantidadeDesejadaEstoque: produto.quantidadeDesejadaEstoque,
      ativo: produto.ativo,
    });
    this.limparMensagens();
    this.mostrarFormulario.set(true);
  }

  fecharFormulario(): void {
    this.mostrarFormulario.set(false);
    this.produtoEmEdicao.set(null);
  }

  salvar(): void {
    if (this.formulario.invalid || this.salvando()) {
      this.formulario.markAllAsTouched();
      return;
    }

    const valores = this.formulario.getRawValue();
    const possuiMedida = valores.medida > 0;
    const possuiUnidade = valores.unidade > 0;

    if (possuiMedida !== possuiUnidade) {
      this.erro.set(
        'Informe a medida e a unidade juntas, ou deixe os dois campos vazios.',
      );
      return;
    }

    const dados: ProdutoSalvar = {
      nome: valores.nome.trim(),
      descricao: valores.descricao.trim() || null,
      codigoCatalogo: valores.codigoCatalogo.trim() || null,
      categoriaId: valores.categoriaId || null,
      marcaId: valores.marcaId || null,
      medida: valores.medida > 0 ? valores.medida : null,
      unidade: valores.unidade ? (valores.unidade as UnidadeMedida) : null,
      precoCusto: valores.precoCusto,
      precoVenda: valores.precoVenda,
      quantidadeDesejadaEstoque: valores.quantidadeDesejadaEstoque,
      ativo: valores.ativo,
    };

    const produtoAtual = this.produtoEmEdicao();
    if (!produtoAtual) {
      dados.quantidadeInicial = valores.quantidadeInicial;
    }

    this.salvando.set(true);
    this.erro.set('');

    const requisicao = produtoAtual
      ? this.produtosService.atualizar(produtoAtual.id, dados)
      : this.produtosService.criar(dados);

    requisicao.subscribe({
      next: (produtoSalvo) => {
        const concluir = (aviso = ''): void => {
          this.salvando.set(false);
          this.fecharFormulario();
          this.mensagem.set(
            (produtoAtual
              ? 'Produto atualizado com sucesso.'
              : 'Produto cadastrado com sucesso.') + aviso,
          );
          this.carregarProdutos();
        };

        const removerFoto = this.removerFoto && !!produtoAtual?.imagemVersao;
        this.imagens.aplicar('produto', produtoSalvo.id, this.fotoNova, removerFoto).subscribe({
          next: () => concluir(),
          error: () => concluir(' Mas a foto não foi enviada: abra o produto e tente de novo.'),
        });
      },
      error: (erro: HttpErrorResponse) => {
        this.salvando.set(false);
        this.erro.set(this.obterMensagemErro(erro));
      },
    });
  }

  excluirProduto(produto: Produto): void {
    if (!window.confirm(`Deseja realmente excluir o produto ${produto.nome}?`))
      return;

    this.produtosService.excluir(produto.id).subscribe({
      next: () => {
        this.mensagem.set('Produto excluído com sucesso.');
        this.carregarProdutos();
      },
      error: (erro: HttpErrorResponse) =>
        this.erro.set(this.obterMensagemErro(erro)),
    });
  }

  formatarUnidade(unidade: UnidadeMedida | null): string {
    return this.unidades.find((item) => item.valor === unidade)?.texto ?? '—';
  }

  private valoresIniciais() {
    return {
      nome: '',
      descricao: '',
      codigoCatalogo: '',
      categoriaId: 0,
      marcaId: 0,
      medida: 0,
      unidade: 0,
      precoCusto: 0,
      precoVenda: 0,
      quantidadeInicial: 0,
      quantidadeDesejadaEstoque: 0,
      ativo: true,
    };
  }

  private limparMensagens(): void {
    this.mensagem.set('');
    this.erro.set('');
  }

  private obterMensagemErro(erro: HttpErrorResponse): string {
    const alternativa =
      erro.status === 404
        ? 'O produto não foi encontrado.'
        : 'Ocorreu um erro ao comunicar com a API. Tente novamente.';

    return obterMensagemErroApi(erro, alternativa);
  }
}
