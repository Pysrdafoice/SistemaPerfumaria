import { HttpErrorResponse } from '@angular/common/http';
import { Location } from '@angular/common';
import { Component, inject, signal } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { finalize } from 'rxjs';

import { ApiErrorResponse, CODIGO_ERRO } from '../../core/auth/auth.models';
import { AuthService } from '../../core/auth/auth.service';
import { obterMensagemErroApi } from '../../core/http/api-error-message';
import { AlternarTemaComponent } from '../../layout/alternar-tema/alternar-tema.component';

type Situacao = 'pronto' | 'confirmado' | 'expirado' | 'utilizado' | 'invalido';

const TITULOS: Record<Situacao, string> = {
  pronto: 'Confirme seu e-mail',
  confirmado: 'E-mail confirmado',
  expirado: 'Este link expirou',
  utilizado: 'Este link já foi utilizado',
  invalido: 'Link inválido',
};

/**
 * Página aberta pelo link do e-mail. A confirmação exige um clique: programas de e-mail abrem os links
 * sozinhos para verificar vírus e confirmariam contas que a pessoa não criou.
 */
@Component({
  selector: 'app-confirmar-email',
  standalone: true,
  imports: [RouterLink, AlternarTemaComponent],
  templateUrl: './confirmar-email.component.html',
  styleUrls: ['../recuperar-senha/recuperar-senha.component.scss', './confirmacao-email.scss'],
})
export class ConfirmarEmailComponent {
  private readonly autenticacao = inject(AuthService);
  private readonly location = inject(Location);
  private readonly token =
    new URLSearchParams(inject(ActivatedRoute).snapshot.fragment ?? '').get('token') ?? '';

  readonly titulos = TITULOS;
  readonly situacao = signal<Situacao>(this.token ? 'pronto' : 'invalido');
  readonly mensagem = signal(
    this.token ? '' : 'O endereço está incompleto. Abra de novo o link do e-mail ou peça outro.',
  );
  readonly carregando = signal(false);
  readonly erro = signal('');

  confirmar(): void {
    this.erro.set('');
    this.carregando.set(true);
    this.autenticacao
      .confirmarEmail(this.token)
      .pipe(finalize(() => this.carregando.set(false)))
      .subscribe({
        next: (resposta) => this.concluir('confirmado', resposta.mensagem),
        error: (erro: HttpErrorResponse) => this.tratarErro(erro),
      });
  }

  private tratarErro(erro: HttpErrorResponse): void {
    const mensagem = obterMensagemErroApi(erro, 'Não foi possível confirmar. Verifique a conexão e tente de novo.');
    switch ((erro.error as ApiErrorResponse | null)?.codigo) {
      case CODIGO_ERRO.tokenExpirado:
        return this.concluir('expirado', mensagem);
      case CODIGO_ERRO.tokenUtilizado:
        return this.concluir('utilizado', mensagem);
      case CODIGO_ERRO.tokenInvalido:
        return this.concluir('invalido', mensagem);
      default:
        // Sem conexão ou limite de tentativas: o link ainda pode valer, então o botão continua na tela.
        this.erro.set(mensagem);
    }
  }

  private concluir(situacao: Situacao, mensagem: string): void {
    this.situacao.set(situacao);
    this.mensagem.set(mensagem);
    // O token já não serve: sai do endereço e do histórico do navegador.
    this.location.replaceState('/confirmar-email');
  }
}
