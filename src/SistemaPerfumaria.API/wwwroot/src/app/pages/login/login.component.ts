import { Component, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { finalize } from 'rxjs';

import { ApiErrorResponse, CODIGO_ERRO } from '../../core/auth/auth.models';
import { AuthService } from '../../core/auth/auth.service';
import { AlternarTemaComponent } from '../../layout/alternar-tema/alternar-tema.component';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [ReactiveFormsModule, RouterLink, AlternarTemaComponent],
  templateUrl: './login.component.html',
  styleUrl: './login.component.scss',
})
export class LoginComponent {
  private readonly formBuilder = inject(FormBuilder);
  private readonly autenticacao = inject(AuthService);
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);

  readonly senhaAlterada = this.route.snapshot.queryParamMap.get('senhaAlterada') === '1';
  readonly carregando = signal(false);
  readonly erro = signal('');

  readonly form = this.formBuilder.nonNullable.group({
    email: ['', [Validators.required, Validators.email]],
    senha: ['', [Validators.required]],
  });

  enviar(): void {
    this.erro.set('');

    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.carregando.set(true);

    this.autenticacao
      .entrar(this.form.getRawValue())
      .pipe(finalize(() => this.carregando.set(false)))
      .subscribe({
        next: () => void this.router.navigateByUrl(this.rotaDeRetorno()),
        error: (resposta: { error?: ApiErrorResponse }) => {
          if (resposta.error?.codigo === CODIGO_ERRO.emailNaoVerificado) {
            void this.router.navigate(['/verifique-seu-email'], {
              state: { email: this.form.controls.email.value.trim(), origem: 'login' },
            });
            return;
          }

          this.erro.set(
            resposta.error?.message ??
              resposta.error?.detail ??
              'Não foi possível entrar. Verifique suas credenciais e a conexão com a API.',
          );
        },
      });
  }

  private rotaDeRetorno(): string {
    const returnUrl = this.route.snapshot.queryParamMap.get('returnUrl');
    return returnUrl === '/painel' || returnUrl?.startsWith('/painel/')
      ? returnUrl
      : '/painel/dashboard';
  }
}
