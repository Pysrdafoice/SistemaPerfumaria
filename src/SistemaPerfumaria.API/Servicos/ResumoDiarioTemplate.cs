using System.Globalization;
using System.Net;
using System.Text;
using SistemaPerfumaria.API.Configuracoes;
using SistemaPerfumaria.API.DTOs;
using SistemaPerfumaria.API.Entidades;
using SistemaPerfumaria.API.Enumeracoes;

namespace SistemaPerfumaria.API.Servicos;

/// <summary>
/// Conteúdo do resumo diário. Usa tabelas e estilos na própria tag porque muitos programas de e-mail
/// ignoram o resto. Todo texto que vem dos cadastros passa por <see cref="Escapar"/>.
/// </summary>
public static class ResumoDiarioTemplate
{
    private const int MaximoPorCategoria = 15;
    private const string Fonte = "font-family:'Segoe UI',Helvetica,Arial,sans-serif;";

    private static readonly (string Titulo, TipoNotificacao[] Tipos)[] Categorias =
    {
        ("Contas vencidas", new[] { TipoNotificacao.BoletoVencido }),
        ("Contas próximas do vencimento", new[] { TipoNotificacao.BoletoAVencer }),
        ("Pagamentos pendentes de clientes", new[] { TipoNotificacao.PagamentoAtrasado, TipoNotificacao.ClienteAPagar }),
        ("Produtos com estoque baixo", new[] { TipoNotificacao.ProdutoEsgotado, TipoNotificacao.EstoqueBaixo }),
        ("Aniversariantes do dia", new[] { TipoNotificacao.AniversarioCliente })
    };

    public static MensagemEmail Montar(
        Usuario usuario, DateOnly dia, IReadOnlyCollection<EventoNotificacao> avisos, FrontendConfiguracao frontend)
    {
        var data = dia.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
        var central = frontend.Link("painel/notificacoes");
        var preferencias = frontend.Link("painel/configuracoes/notificacoes");

        var html = new StringBuilder();
        var texto = new StringBuilder()
            .Append($"MINHA PERFUMARIA\nResumo diário de {data}\n\nOlá, {usuario.Nome}!\n")
            .Append("Estes são os avisos da sua perfumaria para hoje.\n");

        foreach (var (titulo, tipos) in Categorias)
        {
            // Os mais urgentes primeiro, porque a lista pode ser cortada.
            var mensagens = avisos
                .Where(a => tipos.Contains(a.Tipo))
                .OrderBy(a => Array.IndexOf(tipos, a.Tipo))
                .Select(a => a.Mensagem)
                .ToList();
            if (mensagens.Count == 0)
                continue;

            var linhas = mensagens.Take(MaximoPorCategoria).ToList();
            if (mensagens.Count > MaximoPorCategoria)
                linhas.Add($"E mais {mensagens.Count - MaximoPorCategoria} na Central de Notificações.");

            html.Append(Secao($"{titulo} ({mensagens.Count})", linhas));
            texto.Append($"\n{titulo.ToUpperInvariant()} ({mensagens.Count})\n");
            linhas.ForEach(linha => texto.Append($"- {linha}\n"));
        }

        texto.Append($"\nCentral de Notificações: {central}\n\n")
            .Append("E-mail automático, não responda. ")
            .Append($"Para deixar de receber ou escolher os avisos: {preferencias}\n");

        return new MensagemEmail(
            usuario.Email, $"Resumo diário da Minha Perfumaria - {data}",
            Pagina(usuario.Nome, data, html.ToString(), central, preferencias), texto.ToString());
    }

    private static string Secao(string titulo, IEnumerable<string> linhas)
    {
        var itens = string.Concat(linhas.Select(linha => $"""
            <tr><td style="{Fonte}padding:11px 0;border-bottom:1px solid #efe8e1;font-size:15px;line-height:22px;color:#1f181b;">{Escapar(linha)}</td></tr>
            """));

        return $"""
            <tr><td class="lado" style="padding:0 36px 26px;">
            <table role="presentation" width="100%" cellpadding="0" cellspacing="0" border="0">
            <tr><td style="{Fonte}padding:0 0 8px;border-bottom:2px solid #c9a35c;font-size:13px;line-height:20px;font-weight:bold;letter-spacing:1px;color:#8f5e18;">{Escapar(titulo)}</td></tr>
            {itens}
            </table>
            </td></tr>
            """;
    }

    private static string Pagina(string nome, string data, string secoes, string central, string preferencias) => $$"""
        <!DOCTYPE html>
        <html lang="pt-BR">
        <head>
        <meta charset="utf-8">
        <meta name="viewport" content="width=device-width, initial-scale=1">
        <meta name="color-scheme" content="light">
        <title>Resumo diário</title>
        <style>@media (max-width:480px){.lado{padding-left:20px!important;padding-right:20px!important} }</style>
        </head>
        <body style="margin:0;padding:0;background-color:#f6f1ec;">
        <table role="presentation" width="100%" cellpadding="0" cellspacing="0" border="0" bgcolor="#f6f1ec" style="background-color:#f6f1ec;">
        <tr><td align="center" style="padding:28px 12px;">
        <table role="presentation" width="100%" cellpadding="0" cellspacing="0" border="0" bgcolor="#ffffff" style="max-width:600px;background-color:#ffffff;border:1px solid #e7ddd4;">
        <tr><td class="lado" align="center" bgcolor="#241d22" style="{{Fonte}}padding:28px 36px;background-color:#241d22;border-bottom:3px solid #c9a35c;font-size:22px;line-height:30px;letter-spacing:2px;color:#e3c58a;">Minha Perfumaria</td></tr>
        <tr><td class="lado" style="{{Fonte}}padding:32px 36px 26px;color:#1f181b;">
        <h1 style="margin:0;font-size:26px;line-height:34px;font-weight:normal;">Resumo diário</h1>
        <p style="margin:4px 0 20px;font-size:14px;line-height:20px;color:#8f5e18;">{{data}}</p>
        <p style="margin:0;font-size:15px;line-height:23px;">Olá, {{Escapar(nome)}}!<br>Estes são os avisos da sua perfumaria para hoje.</p>
        </td></tr>
        {{secoes}}
        <tr><td class="lado" align="center" style="padding:6px 36px 36px;">
        <table role="presentation" cellpadding="0" cellspacing="0" border="0"><tr>
        <td align="center" bgcolor="#9e4c5e" style="background-color:#9e4c5e;border-radius:8px;"><a href="{{Escapar(central)}}" style="{{Fonte}}display:inline-block;padding:14px 26px;font-size:15px;line-height:20px;font-weight:bold;color:#ffffff;text-decoration:none;">Abrir a Central de Notificações</a></td>
        </tr></table>
        </td></tr>
        <tr><td class="lado" align="center" bgcolor="#fbf8f5" style="{{Fonte}}padding:20px 36px;background-color:#fbf8f5;border-top:1px solid #e7ddd4;font-size:12px;line-height:19px;color:#665b5e;">E-mail automático da Minha Perfumaria. Não responda esta mensagem.<br><a href="{{Escapar(preferencias)}}" style="color:#9e4c5e;">Escolher os avisos ou deixar de receber</a></td></tr>
        </table>
        </td></tr>
        </table>
        </body>
        </html>
        """;

    private static string Escapar(string valor) => WebUtility.HtmlEncode(valor);
}
