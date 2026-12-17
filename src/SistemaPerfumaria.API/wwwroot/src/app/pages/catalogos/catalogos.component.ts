import { CommonModule } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import { Component, OnInit, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { forkJoin } from 'rxjs';

import { obterMensagemErroApi } from '../../core/http/api-error-message';
import { Categoria, Marca } from '../../core/models/produto.model';
import { CatalogosService } from '../../core/services/catalogos.service';

type TipoCadastro = 'marca' | 'categoria';

@Component({
  selector: 'app-catalogos',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './catalogos.component.html',
  styleUrl: './catalogos.component.scss',
})
export class CatalogosComponent implements OnInit {
  private readonly service = inject(CatalogosService);
  private readonly formBuilder = inject(FormBuilder);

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
    this.tipoEdicao.set(tipo);
    this.idEdicao.set(null);
    this.formulario.reset({ nome: '', ativa: true });
    this.erro.set('');
    this.mensagem.set('');
  }

  editarMarca(marca: Marca): void {
    this.editar('marca', marca.id, marca.nome, marca.ativa);
  }

  editarCategoria(categoria: Categoria): void {
    this.editar('categoria', categoria.id, categoria.nome, categoria.ativa);
  }

  private editar(tipo: TipoCadastro, id: number, nome: string, ativa: boolean): void {
    this.tipoEdicao.set(tipo);
    this.idEdicao.set(id);
    this.formulario.reset({ nome, ativa });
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
    if (!dados.nome) {
      this.formulario.controls.nome.setErrors({ required: true });
      return;
    }

    const id = this.idEdicao();
    const requisicao = tipo === 'marca'
      ? id === null
        ? this.service.criarMarca(dados)
        : this.service.atualizarMarca(id, dados)
      : id === null
        ? this.service.criarCategoria(dados)
        : this.service.atualizarCategoria(id, dados);

    this.salvando.set(true);
    this.erro.set('');
    requisicao.subscribe({
      next: () => {
        this.salvando.set(false);
        this.cancelarEdicao();
        this.mensagem.set(`${tipo === 'marca' ? 'Marca' : 'Categoria'} salva com sucesso.`);
        this.carregar();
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
