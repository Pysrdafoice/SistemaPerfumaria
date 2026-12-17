import { CommonModule } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import { Component, OnInit, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';

import { Cliente, ClienteSalvar } from '../../core/models/cliente.model';
import { obterMensagemErroApi } from '../../core/http/api-error-message';
import { ClientesService } from '../../core/services/clientes.service';
import {
  mascararTelefone,
  normalizarTelefone,
  validarTelefoneBrasileiro,
} from '../../core/forms/telefone';

@Component({
  selector: 'app-clientes',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './clientes.component.html',
  styleUrl: './clientes.component.scss',
})
export class ClientesComponent implements OnInit {
  private readonly clientesService = inject(ClientesService);
  private readonly formBuilder = inject(FormBuilder);

  readonly clientes = signal<Cliente[]>([]);
  readonly carregando = signal(false);
  readonly salvando = signal(false);
  readonly mostrarFormulario = signal(false);
  readonly erro = signal('');
  readonly mensagem = signal('');
  readonly termoBusca = signal('');
  readonly clienteEmEdicao = signal<Cliente | null>(null);

  readonly formulario = this.formBuilder.nonNullable.group({
    nome: ['', [Validators.required, Validators.maxLength(150)]],
    telefone: ['', [Validators.required, validarTelefoneBrasileiro]],
    email: ['', [Validators.email, Validators.maxLength(150)]],
    nivel: [1, [Validators.required]],
    ativo: [true],
    observacao: ['', [Validators.maxLength(500)]],
  });

  ngOnInit(): void {
    this.carregarClientes();
  }

  carregarClientes(): void {
    this.carregando.set(true);
    this.erro.set('');

    this.clientesService.listar(this.termoBusca()).subscribe({
      next: (clientes) => {
        this.clientes.set(clientes);
        this.carregando.set(false);
      },
      error: () => {
        this.erro.set(
          'Não foi possível carregar os clientes. Verifique a conexão com a API.',
        );
        this.carregando.set(false);
      },
    });
  }

  pesquisar(termo: string): void {
    this.termoBusca.set(termo);
    this.carregarClientes();
  }

  novoCliente(): void {
    this.clienteEmEdicao.set(null);
    this.formulario.reset({
      nome: '',
      telefone: '',
      email: '',
      nivel: 1,
      ativo: true,
      observacao: '',
    });
    this.mensagem.set('');
    this.erro.set('');
    this.mostrarFormulario.set(true);
  }

  editarCliente(cliente: Cliente): void {
    this.clienteEmEdicao.set(cliente);
    this.formulario.reset({
      nome: cliente.nome,
      telefone: this.telefoneParaTela(cliente.telefone),
      email: cliente.email ?? '',
      nivel: cliente.nivel,
      ativo: cliente.ativo,
      observacao: cliente.observacao ?? '',
    });
    this.mensagem.set('');
    this.erro.set('');
    this.mostrarFormulario.set(true);
  }

  fecharFormulario(): void {
    this.mostrarFormulario.set(false);
    this.clienteEmEdicao.set(null);
  }

  aplicarMascaraTelefone(evento: Event): void {
    const campo = evento.target as HTMLInputElement;
    const formatado = mascararTelefone(campo.value);
    campo.value = formatado;
    this.formulario.controls.telefone.setValue(formatado);
  }

  telefoneParaTela(valor: string): string {
    return normalizarTelefone(valor).length === 11 ? mascararTelefone(valor) : valor;
  }

  salvar(): void {
    if (this.formulario.invalid || this.salvando()) {
      this.formulario.markAllAsTouched();
      return;
    }

    const valores = this.formulario.getRawValue();
    const dados: ClienteSalvar = {
      nome: valores.nome.trim(),
      telefone: normalizarTelefone(valores.telefone),
      email: valores.email.trim() || null,
      nivel: Number(valores.nivel),
      ativo: valores.ativo,
      observacao: valores.observacao.trim() || null,
    };

    const clienteAtual = this.clienteEmEdicao();
    this.salvando.set(true);
    this.erro.set('');

    const requisicao = clienteAtual
      ? this.clientesService.atualizar(clienteAtual.id, dados)
      : this.clientesService.criar(dados);

    requisicao.subscribe({
      next: () => {
        this.salvando.set(false);
        this.fecharFormulario();
        this.mensagem.set(
          clienteAtual
            ? 'Cliente atualizado com sucesso.'
            : 'Cliente cadastrado com sucesso.',
        );
        this.carregarClientes();
      },
      error: (erro: HttpErrorResponse) => {
        this.salvando.set(false);
        this.erro.set(this.obterMensagemErro(erro));
      },
    });
  }

  excluirCliente(cliente: Cliente): void {
    const confirmar = window.confirm(
      `Deseja realmente excluir o cadastro de ${cliente.nome}?`,
    );

    if (!confirmar) return;

    this.clientesService.excluir(cliente.id).subscribe({
      next: () => {
        this.mensagem.set('Cliente excluído com sucesso.');
        this.carregarClientes();
      },
      error: (erro: HttpErrorResponse) =>
        this.erro.set(this.obterMensagemErro(erro)),
    });
  }

  private obterMensagemErro(erro: HttpErrorResponse): string {
    const alternativa =
      erro.status === 404
        ? 'O cliente não foi encontrado.'
        : erro.status === 409
          ? 'Não foi possível concluir: existe um conflito com este cadastro.'
          : 'Ocorreu um erro ao comunicar com a API. Tente novamente.';

    return obterMensagemErroApi(erro, alternativa);
  }
}
