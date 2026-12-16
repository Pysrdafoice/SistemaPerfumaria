import { CommonModule } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';

import { obterMensagemErroApi } from '../../core/http/api-error-message';
import { Cliente } from '../../core/models/cliente.model';
import { Nota, NotaCriar } from '../../core/models/nota.model';
import { ClientesService } from '../../core/services/clientes.service';
import { NotasService } from '../../core/services/notas.service';

@Component({
  selector: 'app-notas',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './notas.component.html',
  styleUrl: './notas.component.scss',
})
export class NotasComponent implements OnInit {
  private readonly notasService = inject(NotasService);
  private readonly clientesService = inject(ClientesService);
  private readonly formBuilder = inject(FormBuilder);

  readonly notas = signal<Nota[]>([]);
  readonly clientes = signal<Cliente[]>([]);
  readonly carregando = signal(false);
  readonly salvando = signal(false);
  readonly notaEmEdicao = signal<Nota | null>(null);
  readonly mostrandoFormulario = signal(false);
  readonly erro = signal('');
  readonly mensagem = signal('');
  readonly termoBusca = signal('');
  readonly clienteFiltro = signal<number | null>(null);
  readonly notasFiltradas = computed(() => {
    const termo = this.termoBusca().trim().toLocaleLowerCase('pt-BR');
    if (!termo) return this.notas();
    return this.notas().filter((nota) =>
      [nota.topico, nota.texto, nota.nomeCliente].some((valor) =>
        valor?.toLocaleLowerCase('pt-BR').includes(termo),
      ),
    );
  });

  readonly formulario = this.formBuilder.nonNullable.group({
    topico: ['', [Validators.maxLength(100)]],
    texto: ['', [Validators.maxLength(2000)]],
    clienteId: [''],
  });

  ngOnInit(): void {
    this.carregarClientes();
    this.carregarNotas();
  }

  carregarClientes(): void {
    this.clientesService.listar().subscribe({
      next: (clientes) =>
        this.clientes.set(clientes.filter((cliente) => cliente.ativo)),
      error: () =>
        this.erro.set('Não foi possível carregar a lista de clientes.'),
    });
  }

  carregarNotas(): void {
    this.carregando.set(true);
    this.erro.set('');
    this.notasService.listar(this.clienteFiltro()).subscribe({
      next: (notas) => {
        this.notas.set(
          [...notas].sort(
            (a, b) =>
              new Date(b.criadoEm).getTime() - new Date(a.criadoEm).getTime(),
          ),
        );
        this.carregando.set(false);
      },
      error: (erro: HttpErrorResponse) => {
        this.erro.set(this.mensagemErro(erro));
        this.carregando.set(false);
      },
    });
  }

  novoRegistro(): void {
    this.notaEmEdicao.set(null);
    this.formulario.reset({ topico: '', texto: '', clienteId: '' });
    this.formulario.markAsPristine();
    this.erro.set('');
    this.mostrandoFormulario.set(true);
  }

  editar(nota: Nota): void {
    this.notaEmEdicao.set(nota);
    this.formulario.reset({
      topico: nota.topico ?? '',
      texto: nota.texto ?? '',
      clienteId: nota.clienteId?.toString() ?? '',
    });
    this.erro.set('');
    this.mostrandoFormulario.set(true);
  }

  fecharFormulario(): void {
    this.mostrandoFormulario.set(false);
  }

  salvar(): void {
    if (this.formulario.invalid || this.salvando()) {
      this.formulario.markAllAsTouched();
      return;
    }

    const valores = this.formulario.getRawValue();
    const topico = valores.topico.trim();
    const texto = valores.texto.trim();
    if (!topico && !texto) {
      this.erro.set('Informe um tópico ou escreva o conteúdo da anotação.');
      return;
    }

    const dados: NotaCriar = {
      topico: topico || null,
      texto: texto || null,
      clienteId: valores.clienteId ? Number(valores.clienteId) : null,
    };

    this.salvando.set(true);
    this.erro.set('');
    const notaAtual = this.notaEmEdicao();
    const requisicao = notaAtual
      ? this.notasService.atualizar(notaAtual.id, dados)
      : this.notasService.criar(dados);

    requisicao.subscribe({
      next: (nota) => {
        this.notas.update((atuais) =>
          notaAtual
            ? atuais.map((item) => (item.id === nota.id ? nota : item))
            : [nota, ...atuais],
        );
        this.salvando.set(false);
        this.mostrandoFormulario.set(false);
        this.notaEmEdicao.set(null);
        this.mensagem.set(
          notaAtual
            ? 'Anotação atualizada com sucesso.'
            : 'Anotação salva com sucesso.',
        );
      },
      error: (erro: HttpErrorResponse) => {
        this.salvando.set(false);
        this.erro.set(this.mensagemErro(erro));
      },
    });
  }

  excluir(nota: Nota): void {
    const titulo = nota.topico || 'esta anotação';
    if (!window.confirm(`Deseja realmente excluir ${titulo}?`)) return;

    this.notasService.excluir(nota.id).subscribe({
      next: () => {
        this.notas.update((atuais) =>
          atuais.filter((item) => item.id !== nota.id),
        );
        this.mensagem.set('Anotação excluída.');
        this.erro.set('');
      },
      error: (erro: HttpErrorResponse) =>
        this.erro.set(this.mensagemErro(erro)),
    });
  }

  filtrarCliente(valor: string): void {
    this.clienteFiltro.set(valor ? Number(valor) : null);
    this.carregarNotas();
  }

  atualizarBusca(valor: string): void {
    this.termoBusca.set(valor);
  }

  private mensagemErro(erro: HttpErrorResponse): string {
    const alternativa =
      erro.status === 401 || erro.status === 403
        ? 'Sua sessão não está autorizada. Entre novamente no sistema.'
        : erro.status === 404
          ? 'A anotação ou o cliente relacionado não foi encontrado.'
          : 'Não foi possível concluir a operação. Verifique a conexão com a API e tente novamente.';

    return obterMensagemErroApi(erro, alternativa);
  }
}
