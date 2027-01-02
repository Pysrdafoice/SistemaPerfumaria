namespace SistemaPerfumaria.API.Regras;

/// <summary>Códigos lidos pelo site (wwwroot/src/app/core/auth/auth.models.ts). Devem ser iguais nos dois lados.</summary>
public static class CodigosDeErro
{
    public const string EmailNaoVerificado = "email_nao_verificado";
    public const string TokenInvalido = "token_invalido";
    public const string TokenExpirado = "token_expirado";
    public const string TokenUtilizado = "token_utilizado";
}
