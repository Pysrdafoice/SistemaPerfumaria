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

export interface ApiErrorResponse {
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
