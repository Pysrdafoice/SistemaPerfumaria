import { CommonModule } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import { Component, OnInit, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { RouterLink } from '@angular/router';

import { ConfiguracoesService } from '../../core/services/configuracoes.service';
import { ConfiguracaoNegocioAtualizar } from '../../core/models/configuracao-negocio.model';
import {
  mascararTelefone,
  normalizarTelefone,
  validarTelefoneBrasileiro,
} from '../../core/forms/telefone';

@Component({
  selector: 'app-configuracoes',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterLink],
  templateUrl: './configuracoes.component.html',
  styleUrl: './configuracoes.component.scss',
})
export class ConfiguracoesComponent implements OnInit {
  private readonly service = inject(ConfiguracoesService);
  private readonly formBuilder = inject(FormBuilder);

  readonly carregando = signal(false);
  readonly salvando = signal(false);
  readonly erro = signal('');
  readonly mensagem = signal('');

  readonly formulario = this.formBuilder.nonNullable.group({
    nomeEstabelecimento: ['', [Validators.required, Validators.maxLength(150)]],
    nomeResponsavel: ['', [Validators.maxLength(150)]],
    telefone: ['', [validarTelefoneBrasileiro]],
    email: ['', [Validators.email, Validators.maxLength(150)]],
    endereco: ['', [Validators.maxLength(250)]],
  });

  ngOnInit(): void {
    this.carregar();
  }

  carregar(): void {
    this.carregando.set(true);
    this.erro.set('');
    this.service.obter().subscribe({
      next: (configuracao) => {
        this.formulario.reset({
          nomeEstabelecimento: configuracao?.nomeEstabelecimento ?? '',
          nomeResponsavel: configuracao?.nomeResponsavel ?? '',
          telefone: configuracao?.telefone
            ? this.telefoneParaTela(configuracao.telefone)
            : '',
          email: configuracao?.email ?? '',
          endereco: configuracao?.endereco ?? '',
        });
        this.carregando.set(false);
      },
      error: (erro: HttpErrorResponse) => {
        this.erro.set(this.mensagemErro(erro));
        this.carregando.set(false);
      },
    });
  }

  aplicarMascaraTelefone(evento: Event): void {
    const campo = evento.target as HTMLInputElement;
    const formatado = mascararTelefone(campo.value);
    campo.value = formatado;
    this.formulario.controls.telefone.setValue(formatado);
  }

  private telefoneParaTela(valor: string): string {
    return normalizarTelefone(valor).length === 11 ? mascararTelefone(valor) : valor;
  }

  salvar(): void {
    if (this.formulario.invalid || this.salvando()) {
      this.formulario.markAllAsTouched();
      return;
    }

    const valores = this.formulario.getRawValue();
    const dados: ConfiguracaoNegocioAtualizar = {
      nomeEstabelecimento: valores.nomeEstabelecimento.trim(),
      nomeResponsavel: this.normalizar(valores.nomeResponsavel),
      telefone: normalizarTelefone(valores.telefone) || null,
      email: this.normalizar(valores.email)?.toLowerCase() ?? null,
      endereco: this.normalizar(valores.endereco),
    };

    if (!dados.nomeEstabelecimento) {
      this.formulario.controls.nomeEstabelecimento.setErrors({
        required: true,
      });
      return;
    }

    this.salvando.set(true);
    this.erro.set('');
    this.mensagem.set('');
    this.service.atualizar(dados).subscribe({
      next: (configuracao) => {
        this.formulario.patchValue({
          nomeEstabelecimento: configuracao.nomeEstabelecimento,
          nomeResponsavel: configuracao.nomeResponsavel ?? '',
          telefone: configuracao.telefone
            ? this.telefoneParaTela(configuracao.telefone)
            : '',
          email: configuracao.email ?? '',
          endereco: configuracao.endereco ?? '',
        });
        this.salvando.set(false);
        this.mensagem.set('Configurações salvas com sucesso.');
        this.formulario.markAsPristine();
      },
      error: (erro: HttpErrorResponse) => {
        this.salvando.set(false);
        this.erro.set(this.mensagemErro(erro));
      },
    });
  }

  private normalizar(valor: string): string | null {
    const limpo = valor.trim();
    return limpo || null;
  }

  private mensagemErro(erro: HttpErrorResponse): string {
    const detalhe =
      erro.error?.detail ?? erro.error?.message ?? erro.error?.title;
    if (typeof detalhe === 'string') return detalhe;
    if (erro.status === 0)
      return 'Não foi possível conectar à API. Verifique se o backend está em execução.';
    if (erro.status === 401) return 'Sua sessão expirou. Entre novamente.';
    if (erro.status === 403)
      return 'Você não tem permissão para alterar estas configurações.';
    if (erro.status === 400)
      return 'Confira os campos. O nome da loja é obrigatório e o e-mail deve ser válido.';
    return 'Não foi possível carregar ou salvar as configurações. Tente novamente.';
  }
}
