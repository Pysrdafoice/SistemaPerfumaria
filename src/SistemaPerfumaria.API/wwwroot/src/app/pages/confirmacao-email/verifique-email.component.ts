import { Component, DestroyRef, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { HttpErrorResponse } from '@angular/common/http';
import { finalize } from 'rxjs';

import { EstadoVerificacaoEmail } from '../../core/auth/auth.models';
import { AuthService } from '../../core/auth/auth.service';
import { obterMensagemErroApi } from '../../core/http/api-error-message';
import { AlternarTemaComponent } from '../../layout/alternar-tema/alternar-tema.component';

/** Igual ao intervalo da API (VerificacaoEmailServico.SegundosEntreEnvios). */
const SEGUNDOS_ENTRE_ENVIOS = 60;

/** Avisa que o link de confirmação foi enviado e permite pedir outro. */
@Component({
  selector: 'app-verifique-email',
  standalone: true,
  imports: [ReactiveFormsModule, RouterLink, AlternarTemaComponent],
  templateUrl: './verifique-email.component.html',
  styleUrls: ['../recuperar-senha/recuperar-senha.component.scss', './confirmacao-email.scss'],
})
export class VerifiqueEmailComponent {
  private readonly autenticacao = inject(AuthService);
  private readonly estado = (history.state ?? {}) as EstadoVerificacaoEmail;
  private temporizador?: ReturnType<typeof setInterval>;

  /** Vazio quando a página é aberta direto, sem vir do cadastro nem do login. */
  readonly email = signal(this.estado.email ?? '');
  readonly origem = this.estado.origem;
  readonly carregando = signal(false);
  readonly erro = signal('');
  readonly aviso = signal('');
  readonly espera = signal(0);

  readonly form = inject(FormBuilder).nonNullable.group({
    email: [this.email(), [Validators.required, Validators.email]],
  });

  constructor() {
    inject(DestroyRef).onDestroy(() => clearInterval(this.temporizador));
    if (this.origem === 'cadastro' || this.origem === 'falha-no-envio') this.iniciarEspera();
  }

  reenviar(): void {
    this.erro.set('');
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const email = this.form.controls.email.value.trim();
    this.carregando.set(true);
    this.autenticacao
      .reenviarConfirmacao(email)
      .pipe(finalize(() => this.carregando.set(false)))
      .subscribe({
        next: (resposta) => {
          this.email.set(email);
          this.aviso.set(resposta.mensagem);
          this.iniciarEspera();
        },
        error: (erro: HttpErrorResponse) =>
          this.erro.set(
            obterMensagemErroApi(erro, 'Não foi possível pedir o reenvio. Verifique a conexão e tente de novo.'),
          ),
      });
  }

  private iniciarEspera(): void {
    clearInterval(this.temporizador);
    const fim = Date.now() + SEGUNDOS_ENTRE_ENVIOS * 1000;
    this.espera.set(SEGUNDOS_ENTRE_ENVIOS);
    this.temporizador = setInterval(() => {
      this.espera.set(Math.max(0, Math.ceil((fim - Date.now()) / 1000)));
      if (this.espera() === 0) clearInterval(this.temporizador);
    }, 1000);
  }
}
