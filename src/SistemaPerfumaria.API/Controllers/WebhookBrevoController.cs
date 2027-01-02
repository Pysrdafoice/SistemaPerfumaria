using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemaPerfumaria.API.Configuracoes;
using SistemaPerfumaria.API.DTOs;
using SistemaPerfumaria.API.Interfaces;

namespace SistemaPerfumaria.API.Controllers;

/// <summary>
/// Avisos do Brevo sobre o destino dos resumos. É o que diferencia "aceito" de "entregue". Exige o segredo
/// Email:SegredoWebhook no cabeçalho X-Webhook-Segredo. Sem o segredo configurado, fica fechado.
/// </summary>
[ApiController]
[AllowAnonymous]
[Route("api/webhooks/brevo")]
public class WebhookBrevoController : ControllerBase
{
    private static readonly string[] Recusas = ["hard_bounce", "blocked", "invalid_email"];

    /// <summary>Responde igual para mensagens desconhecidas, como as de recuperação de senha.</summary>
    [HttpPost]
    public async Task<IActionResult> Receber(
        [FromBody] EventoBrevoDto evento,
        [FromServices] EmailConfiguracao configuracao,
        [FromServices] IEnvioEmailRepositorio envios,
        [FromServices] TimeProvider relogio)
    {
        Segredo.Exigir(Request, "X-Webhook-Segredo", configuracao.SegredoWebhook);

        if (!string.IsNullOrEmpty(evento.Identificador))
        {
            if (evento.Evento == "delivered")
                await envios.ConfirmarEntregaAsync(evento.Identificador, relogio.GetUtcNow().UtcDateTime);
            else if (Recusas.Contains(evento.Evento))
                await envios.RegistrarRecusaAsync(evento.Identificador, $"O Brevo informou: {evento.Evento}.");
        }

        return NoContent();
    }
}
