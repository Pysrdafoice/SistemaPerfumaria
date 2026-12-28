import { CommonModule } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';

import { Cliente, ClienteSalvar } from '../../core/models/cliente.model';
import { obterMensagemErroApi } from '../../core/http/api-error-message';
import { ClientesService } from '../../core/services/clientes.service';
import {
  mascararTelefone,
  normalizarTelefone,
  validarTelefoneBrasileiro,
} from '../../core/forms/telefone';

export type FiltroAniversario = 'todos' | 'hoje' | 'semana' | 'mes';

function proximoAniversario(ano: number, mes: number, dia: number): Date {
  const data = new Date(ano, mes - 1, dia);
  // 29/02 em ano que não é bissexto: comemora no dia 28/02.
  return data.getMonth() === mes - 1 ? data : new Date(ano, mes - 1, 28);
}

/** Quantos dias faltam para o próximo aniversário (0 = hoje). */
export function diasParaAniversario(nascimento: string, hoje: Date): number {
  const [, mes, dia] = nascimento.split('-').map(Number);
  const base = new Date(hoje.getFullYear(), hoje.getMonth(), hoje.getDate());
  let alvo = proximoAniversario(base.getFullYear(), mes, dia);
  if (alvo < base) alvo = proximoAniversario(base.getFullYear() + 1, mes, dia);
  return Math.round((alvo.getTime() - base.getTime()) / 86_400_000);
}

function dataIsoLocal(data: Date): string {
  const mes = String(data.getMonth() + 1).padStart(2, '0');
  const dia = String(data.getDate()).padStart(2, '0');
  return `${data.getFullYear()}-${mes}-${dia}`;
}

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

  private readonly hoje = new Date();
  readonly hojeIso = dataIsoLocal(this.hoje);
  readonly filtroAniversario = signal<FiltroAniversario>('todos');
  readonly filtrosAniversario: { valor: FiltroAniversario; texto: string }[] = [
    { valor: 'todos', texto: 'Todos' },
    { valor: 'hoje', texto: 'Aniversariantes de hoje' },
    { valor: 'semana', texto: 'Próximos 7 dias' },
    { valor: 'mes', texto: 'Neste mês' },
  ];

  /** Lista já filtrada por aniversário. Nos filtros de aniversário, o mais próximo vem primeiro. */
  readonly clientesVisiveis = computed(() => {
    const filtro = this.filtroAniversario();
    const lista = this.clientes();
    if (filtro === 'todos') return lista;

    return lista
      .filter((cliente) => {
        if (!cliente.dataNascimento) return false;
        const dias = diasParaAniversario(cliente.dataNascimento, this.hoje);
        if (filtro === 'hoje') return dias === 0;
        if (filtro === 'semana') return dias <= 7;
        return Number(cliente.dataNascimento.split('-')[1]) === this.hoje.getMonth() + 1;
      })
      .sort(
        (a, b) =>
          diasParaAniversario(a.dataNascimento!, this.hoje) -
          diasParaAniversario(b.dataNascimento!, this.hoje),
      );
  });

  readonly formulario = this.formBuilder.nonNullable.group({
    nome: ['', [Validators.required, Validators.maxLength(150)]],
    telefone: ['', [Validators.required, validarTelefoneBrasileiro]],
    email: ['', [Validators.email, Validators.maxLength(150)]],
    dataNascimento: [''],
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

  escolherFiltroAniversario(filtro: FiltroAniversario): void {
    this.filtroAniversario.set(filtro);
  }

  /** Texto curto para a coluna de aniversário: "15/03 · hoje" ou "15/03 · em 12 dias". */
  textoAniversario(cliente: Cliente): string {
    if (!cliente.dataNascimento) return '—';
    const [, mes, dia] = cliente.dataNascimento.split('-');
    const dias = diasParaAniversario(cliente.dataNascimento, this.hoje);
    const quando = dias === 0 ? 'hoje' : dias === 1 ? 'amanhã' : `em ${dias} dias`;
    return `${dia}/${mes} · ${quando}`;
  }

  fazAniversarioHoje(cliente: Cliente): boolean {
    return !!cliente.dataNascimento && diasParaAniversario(cliente.dataNascimento, this.hoje) === 0;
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
      dataNascimento: '',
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
      dataNascimento: cliente.dataNascimento ?? '',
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
      dataNascimento: valores.dataNascimento || null,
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
