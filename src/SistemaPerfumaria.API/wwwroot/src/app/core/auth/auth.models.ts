export interface LoginRequest {
  email: string;
  senha: string;
}

export interface LoginResponse {
  token: string;
  expiraEmUtc: string;
  nome: string;
}

export interface CadastroRequest {
  nome: string;
  email: string;
  senha: string;
}

export interface ApiErrorResponse {
  message?: string;
  detail?: string;
  title?: string;
}
