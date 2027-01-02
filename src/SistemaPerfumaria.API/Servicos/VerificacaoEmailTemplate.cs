using System.Net;
using SistemaPerfumaria.API.DTOs;
using SistemaPerfumaria.API.Entidades;

namespace SistemaPerfumaria.API.Servicos;

/// <summary>E-mail de confirmação do cadastro, com o mesmo visual do resumo diário.</summary>
public static class VerificacaoEmailTemplate
{
    private const string Fonte = "font-family:'Segoe UI',Helvetica,Arial,sans-serif;";

    public static MensagemEmail Montar(Usuario usuario, string link) => new(
        usuario.Email, "Confirme seu e-mail na Minha Perfumaria", Pagina(Escapar(usuario.Nome), Escapar(link)),
        $"""
        MINHA PERFUMARIA

        Olá, {usuario.Nome}!

        Para concluir seu cadastro, confirme seu e-mail neste link:
        {link}

        Ele vale por {VerificacaoEmailServico.MinutosDeValidade} minutos e só pode ser usado uma vez.

        Não criou esta conta? Não abra o link e ignore este e-mail. Sem a confirmação, ninguém entra nela.

        E-mail automático, não responda.
        """);

    private static string Pagina(string nome, string link) => $$"""
        <!DOCTYPE html>
        <html lang="pt-BR">
        <head>
        <meta charset="utf-8">
        <meta name="viewport" content="width=device-width, initial-scale=1">
        <meta name="color-scheme" content="light">
        <title>Confirme seu e-mail</title>
        <style>@media (max-width:480px){.lado{padding-left:20px!important;padding-right:20px!important} }</style>
        </head>
        <body style="margin:0;padding:0;background-color:#f6f1ec;">
        <table role="presentation" width="100%" cellpadding="0" cellspacing="0" border="0" bgcolor="#f6f1ec" style="background-color:#f6f1ec;">
        <tr><td align="center" style="padding:28px 12px;">
        <table role="presentation" width="100%" cellpadding="0" cellspacing="0" border="0" bgcolor="#ffffff" style="max-width:600px;background-color:#ffffff;border:1px solid #e7ddd4;">
        <tr><td class="lado" align="center" bgcolor="#241d22" style="{{Fonte}}padding:28px 36px;background-color:#241d22;border-bottom:3px solid #c9a35c;font-size:22px;line-height:30px;letter-spacing:2px;color:#e3c58a;">Minha Perfumaria</td></tr>
        <tr><td class="lado" style="{{Fonte}}padding:32px 36px 26px;color:#1f181b;">
        <h1 style="margin:0 0 20px;font-size:26px;line-height:34px;font-weight:normal;">Confirme seu e-mail</h1>
        <p style="margin:0;font-size:15px;line-height:23px;">Olá, {{nome}}!<br>Falta só um passo para concluir seu cadastro.</p>
        </td></tr>
        <tr><td class="lado" align="center" style="padding:6px 36px 30px;">
        <table role="presentation" cellpadding="0" cellspacing="0" border="0"><tr>
        <td align="center" bgcolor="#9e4c5e" style="background-color:#9e4c5e;border-radius:8px;"><a href="{{link}}" style="{{Fonte}}display:inline-block;padding:14px 26px;font-size:15px;line-height:20px;font-weight:bold;color:#ffffff;text-decoration:none;">Confirmar meu e-mail</a></td>
        </tr></table>
        </td></tr>
        <tr><td class="lado" style="{{Fonte}}padding:0 36px 32px;font-size:14px;line-height:22px;color:#665b5e;">
        <p style="margin:0 0 14px;">O link vale por {{VerificacaoEmailServico.MinutosDeValidade}} minutos e só pode ser usado uma vez.</p>
        <p style="margin:0 0 14px;">O botão não abriu? Copie este endereço no navegador:<br><span style="word-break:break-all;color:#9e4c5e;">{{link}}</span></p>
        <p style="margin:0;">Não criou esta conta? Não abra o link e ignore este e-mail. Sem a confirmação, ninguém entra nela.</p>
        </td></tr>
        <tr><td class="lado" align="center" bgcolor="#fbf8f5" style="{{Fonte}}padding:20px 36px;background-color:#fbf8f5;border-top:1px solid #e7ddd4;font-size:12px;line-height:19px;color:#665b5e;">E-mail automático da Minha Perfumaria. Não responda esta mensagem.</td></tr>
        </table>
        </td></tr>
        </table>
        </body>
        </html>
        """;

    private static string Escapar(string valor) => WebUtility.HtmlEncode(valor);
}
