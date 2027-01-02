export interface LoginRequest {
  email: string;
  senha: string;
}

export interface LoginResponse {
  token: string;
  expiraEmUtc: string;
  nome: string;
  /** Verdadeiro quando o usuário ainda não aceitou a versão vigente da Política de Privacidade. */
  politicaPendente?: boolean;
}

export interface CadastroRequest {
  nome: string;
  email: string;
  senha: string;
  aceitouPolitica: boolean;
  versaoPolitica: string;
}

/** Não traz sessão: a conta só entra depois de confirmar o e-mail. */
export interface CadastroResponse {
  email: string;
  /** Falso quando o e-mail de confirmação não saiu e é preciso pedir o reenvio. */
  emailEnviado: boolean;
}

/** Códigos enviados pela API (Regras/CodigosDeErro.cs). Devem ser iguais nos dois lados. */
export const CODIGO_ERRO = {
  emailNaoVerificado: 'email_nao_verificado',
  tokenInvalido: 'token_invalido',
  tokenExpirado: 'token_expirado',
  tokenUtilizado: 'token_utilizado',
} as const;

/** Dados levados à página "Confirme seu e-mail" pelo histórico, para o endereço não aparecer na URL. */
export interface EstadoVerificacaoEmail {
  email?: string;
  origem?: 'cadastro' | 'falha-no-envio' | 'login';
}

export interface ApiErrorResponse {
  codigo?: string;
  message?: string;
  detail?: string;
  title?: string;
}

export interface RedefinirSenhaRequest {
  email: string;
  codigo: string;
  novaSenha: string;
}

export interface MensagemResponse {
  mensagem: string;
}
