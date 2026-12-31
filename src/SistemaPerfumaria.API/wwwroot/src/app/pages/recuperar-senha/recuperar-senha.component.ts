import { Component, inject, signal } from '@angular/core';
import {
  AbstractControl,
  FormBuilder,
  ReactiveFormsModule,
  ValidationErrors,
  Validators,
} from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { finalize } from 'rxjs';

import { ApiErrorResponse } from '../../core/auth/auth.models';
import { AuthService } from '../../core/auth/auth.service';
import { AlternarTemaComponent } from '../../layout/alternar-tema/alternar-tema.component';

type Etapa = 'email' | 'codigo';

const TAMANHO_MINIMO_SENHA = 10;

function senhasIguais(grupo: AbstractControl): ValidationErrors | null {
  const nova = grupo.get('novaSenha')?.value as string;
  const confirmacao = grupo.get('confirmacao')?.value as string;
  return nova === confirmacao ? null : { senhasDiferentes: true };
}

@Component({
  selector: 'app-recuperar-senha',
  standalone: true,
  imports: [ReactiveFormsModule, RouterLink, AlternarTemaComponent],
  templateUrl: './recuperar-senha.component.html',
  styleUrl: './recuperar-senha.component.scss',
})
export class RecuperarSenhaComponent {
  private readonly formBuilder = inject(FormBuilder);
  private readonly autenticacao = inject(AuthService);
  private readonly router = inject(Router);

  readonly etapa = signal<Etapa>('email');
  readonly carregando = signal(false);
  readonly erro = signal('');
  readonly aviso = signal('');
  readonly tamanhoMinimoSenha = TAMANHO_MINIMO_SENHA;

  readonly formEmail = this.formBuilder.nonNullable.group({
    email: ['', [Validators.required, Validators.email]],
  });

  readonly formCodigo = this.formBuilder.nonNullable.group(
    {
      codigo: ['', [Validators.required, Validators.pattern(/^\d{6}$/)]],
      novaSenha: ['', [Validators.required, Validators.minLength(TAMANHO_MINIMO_SENHA)]],
      confirmacao: ['', [Validators.required]],
    },
    { validators: senhasIguais },
  );

  constructor() {
    // Se o e-mail já foi digitado no login, envia o código sem pedir de novo.
    const email = (history.state?.email as string | undefined) ?? '';
    if (email) {
      // Esquece o e-mail guardado no histórico: atualizar a página não pode mandar outro código.
      history.replaceState({ ...history.state, email: undefined }, '');
      this.formEmail.controls.email.setValue(email);
      if (this.formEmail.valid) this.enviarEmail();
    }
  }

  /** Pede o código (ou pede outro, na etapa do código). */
  enviarEmail(): void {
    this.erro.set('');

    if (this.formEmail.invalid) {
      this.formEmail.markAllAsTouched();
      return;
    }

    this.carregando.set(true);
    this.autenticacao
      .solicitarRecuperacaoSenha(this.formEmail.controls.email.value.trim())
      .pipe(finalize(() => this.carregando.set(false)))
      .subscribe({
        next: (resposta) => {
          this.aviso.set(resposta.mensagem);
          this.formCodigo.reset();
          this.etapa.set('codigo');
        },
        error: (resposta: { error?: ApiErrorResponse }) => this.erro.set(this.textoDoErro(resposta)),
      });
  }

  redefinir(): void {
    this.erro.set('');

    if (this.formCodigo.invalid) {
      this.formCodigo.markAllAsTouched();
      return;
    }

    const { codigo, novaSenha } = this.formCodigo.getRawValue();
    this.carregando.set(true);
    this.autenticacao
      .redefinirSenha({
        email: this.formEmail.controls.email.value.trim(),
        codigo,
        novaSenha,
      })
      .pipe(finalize(() => this.carregando.set(false)))
      .subscribe({
        next: () => void this.router.navigate(['/login'], { queryParams: { senhaAlterada: 1 } }),
        error: (resposta: { error?: ApiErrorResponse }) => this.erro.set(this.textoDoErro(resposta)),
      });
  }

  trocarEmail(): void {
    this.erro.set('');
    this.aviso.set('');
    this.etapa.set('email');
  }

  private textoDoErro(resposta: { error?: ApiErrorResponse }): string {
    return (
      resposta.error?.message ??
      resposta.error?.detail ??
      'Não foi possível concluir. Verifique a conexão e tente de novo.'
    );
  }
}
