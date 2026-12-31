import { CommonModule } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import { Component, OnInit, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { forkJoin } from 'rxjs';

import { obterMensagemErroApi } from '../../core/http/api-error-message';
import { ImagemAutenticadaDirective } from '../../core/http/imagem-autenticada.directive';
import { Categoria, Marca, MarcaSalvar } from '../../core/models/produto.model';
import { CatalogosService } from '../../core/services/catalogos.service';
import { ImagensService } from '../../core/services/imagens.service';
import { CampoImagemComponent } from '../../shared/campo-imagem/campo-imagem.component';

type TipoCadastro = 'marca' | 'categoria';

@Component({
  selector: 'app-catalogos',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, CampoImagemComponent, ImagemAutenticadaDirective],
  templateUrl: './catalogos.component.html',
  styleUrl: './catalogos.component.scss',
})
export class CatalogosComponent implements OnInit {
  private readonly service = inject(CatalogosService);
  private readonly formBuilder = inject(FormBuilder);
  private readonly imagens = inject(ImagensService);

  // Foto da marca escolhida no formulário. Só é enviada depois de salvar a marca.
  fotoNova: Blob | null = null;
  removerFoto = false;

  urlFoto(marca: Marca): string | null {
    return this.imagens.url('marca', marca.id, marca.imagemVersao);
  }

  /** Foto atual da marca que está sendo editada (nulo em marca nova ou em categoria). */
  fotoDaMarcaEmEdicao(): string | null {
    const id = this.idEdicao();
    if (this.tipoEdicao() !== 'marca' || id === null) return null;
    const marca = this.marcas().find((m) => m.id === id);
    return marca ? this.urlFoto(marca) : null;
  }

  readonly marcas = signal<Marca[]>([]);
  readonly categorias = signal<Categoria[]>([]);
  readonly carregando = signal(false);
  readonly salvando = signal(false);
  readonly tipoEdicao = signal<TipoCadastro | null>(null);
  readonly idEdicao = signal<number | null>(null);
  readonly erro = signal('');
  readonly mensagem = signal('');

  readonly formulario = this.formBuilder.nonNullable.group({
    nome: ['', [Validators.required, Validators.maxLength(100)]],
    ativa: [true],
    // Só para marca (que também é a fornecedora). Vazio = não informado.
    percentualDesconto: [null as number | null, [Validators.min(0), Validators.max(100)]],
    prazoPagamentoDias: [null as number | null, [Validators.min(0), Validators.max(365), Validators.pattern(/^\d+$/)]],
    pedidoMinimoPontos: [null as number | null, [Validators.min(0), Validators.max(100000), Validators.pattern(/^\d+$/)]],
  });

  ngOnInit(): void {
    this.carregar();
  }

  carregar(): void {
    this.carregando.set(true);
    this.erro.set('');
    forkJoin({
      marcas: this.service.listarMarcas(),
      categorias: this.service.listarCategorias(),
    }).subscribe({
      next: (dados) => {
        this.marcas.set(dados.marcas);
        this.categorias.set(dados.categorias);
        this.carregando.set(false);
      },
      error: (erro: HttpErrorResponse) => {
        this.erro.set(obterMensagemErroApi(erro, 'Não foi possível carregar marcas e categorias.'));
        this.carregando.set(false);
      },
    });
  }

  novo(tipo: TipoCadastro): void {
    this.fotoNova = null;
    this.removerFoto = false;
    this.tipoEdicao.set(tipo);
    this.idEdicao.set(null);
    this.formulario.reset({
      nome: '',
      ativa: true,
      percentualDesconto: null,
      prazoPagamentoDias: null,
      pedidoMinimoPontos: null,
    });
    this.erro.set('');
    this.mensagem.set('');
  }

  editarMarca(marca: Marca): void {
    this.editar('marca', marca.id, marca.nome, marca.ativa, marca);
  }

  editarCategoria(categoria: Categoria): void {
    this.editar('categoria', categoria.id, categoria.nome, categoria.ativa, null);
  }

  private editar(
    tipo: TipoCadastro,
    id: number,
    nome: string,
    ativa: boolean,
    marca: Marca | null,
  ): void {
    this.fotoNova = null;
    this.removerFoto = false;
    this.tipoEdicao.set(tipo);
    this.idEdicao.set(id);
    this.formulario.reset({
      nome,
      ativa,
      percentualDesconto: marca?.percentualDesconto ?? null,
      prazoPagamentoDias: marca?.prazoPagamentoDias ?? null,
      pedidoMinimoPontos: marca?.pedidoMinimoPontos ?? null,
    });
    this.erro.set('');
    this.mensagem.set('');
  }

  cancelarEdicao(): void {
    this.tipoEdicao.set(null);
    this.idEdicao.set(null);
  }

  salvar(): void {
    if (this.formulario.invalid || this.salvando()) {
      this.formulario.markAllAsTouched();
      return;
    }

    const tipo = this.tipoEdicao();
    if (!tipo) return;

    const valor = this.formulario.getRawValue();
    const dados = { nome: valor.nome.trim(), ativa: valor.ativa };
    const dadosMarca: MarcaSalvar = {
      ...dados,
      percentualDesconto: valor.percentualDesconto,
      prazoPagamentoDias: valor.prazoPagamentoDias,
      pedidoMinimoPontos: valor.pedidoMinimoPontos,
    };
    if (!dados.nome) {
      this.formulario.controls.nome.setErrors({ required: true });
      return;
    }

    const id = this.idEdicao();
    const requisicao = tipo === 'marca'
      ? id === null
        ? this.service.criarMarca(dadosMarca)
        : this.service.atualizarMarca(id, dadosMarca)
      : id === null
        ? this.service.criarCategoria(dados)
        : this.service.atualizarCategoria(id, dados);

    this.salvando.set(true);
    this.erro.set('');
    requisicao.subscribe({
      next: (salvo) => {
        const concluir = (aviso = ''): void => {
          this.salvando.set(false);
          this.cancelarEdicao();
          this.mensagem.set(`${tipo === 'marca' ? 'Marca' : 'Categoria'} salva com sucesso.${aviso}`);
          this.carregar();
        };

        if (tipo !== 'marca') {
          concluir();
          return;
        }

        const tinhaFoto = !!this.marcas().find((m) => m.id === id)?.imagemVersao;
        this.imagens.aplicar('marca', salvo.id, this.fotoNova, this.removerFoto && tinhaFoto).subscribe({
          next: () => concluir(),
          error: () => concluir(' Mas a foto não foi enviada: abra a marca e tente de novo.'),
        });
      },
      error: (erro: HttpErrorResponse) => {
        this.salvando.set(false);
        this.erro.set(obterMensagemErroApi(erro, 'Não foi possível salvar o cadastro.'));
      },
    });
  }

  excluirMarca(marca: Marca): void {
    if (!window.confirm(`Deseja excluir a marca ${marca.nome}?`)) return;
    this.service.excluirMarca(marca.id).subscribe({
      next: () => {
        this.mensagem.set('Marca excluída com sucesso.');
        this.carregar();
      },
      error: (erro: HttpErrorResponse) =>
        this.erro.set(obterMensagemErroApi(erro, 'Não foi possível excluir a marca. Ela pode estar vinculada a produtos.')),
    });
  }

  excluirCategoria(categoria: Categoria): void {
    if (!window.confirm(`Deseja excluir a categoria ${categoria.nome}?`)) return;
    this.service.excluirCategoria(categoria.id).subscribe({
      next: () => {
        this.mensagem.set('Categoria excluída com sucesso.');
        this.carregar();
      },
      error: (erro: HttpErrorResponse) =>
        this.erro.set(obterMensagemErroApi(erro, 'Não foi possível excluir a categoria. Ela pode estar vinculada a produtos.')),
    });
  }
}
