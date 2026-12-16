import { HttpErrorResponse } from '@angular/common/http';

function textoValido(valor: unknown): string | null {
  if (typeof valor !== 'string') return null;

  const texto = valor.trim();
  if (!texto || texto.startsWith('{') || texto.startsWith('[')) return null;

  return texto;
}

export function obterMensagemErroApi(
  erro: HttpErrorResponse,
  alternativa: string,
): string {
  const corpo: unknown = erro.error;
  if (!corpo || typeof corpo !== 'object') {
    return textoValido(corpo) ?? alternativa;
  }

  const resposta = corpo as Record<string, unknown>;
  const mensagem =
    textoValido(resposta['detail']) ?? textoValido(resposta['message']);
  if (mensagem) return mensagem;

  const errosValidacao = resposta['errors'];
  if (
    errosValidacao &&
    typeof errosValidacao === 'object' &&
    !Array.isArray(errosValidacao)
  ) {
    for (const mensagens of Object.values(
      errosValidacao as Record<string, unknown>,
    )) {
      const lista = Array.isArray(mensagens) ? mensagens : [mensagens];
      for (const item of lista) {
        const mensagemValidacao = textoValido(item);
        if (mensagemValidacao) return mensagemValidacao;
      }
    }
  }

  return alternativa;
}
