using System.ComponentModel.DataAnnotations;
using SistemaPerfumaria.API.Entidades;

namespace SistemaPerfumaria.API.DTOs;

public record ConfiguracaoNotificacaoDto(
    bool NotificarBoletos,
    int DiasAntecedenciaBoletos,
    bool NotificarBoletosVencidos,
    bool NotificarContasReceber,
    int DiasAntecedenciaContasReceber,
    bool NotificarPagamentosAtrasados,
    bool NotificarEstoqueBaixo,
    bool NotificarProdutosEsgotados,
    bool NotificarAniversarios,
    bool ReceberResumoEmail,
    DateTime DataAtualizacao);

/// <summary>
/// Todas as preferências são enviadas juntas. Os campos aceitam nulo só para que um campo esquecido
/// seja recusado, em vez de desligar um aviso sem ninguém pedir.
/// </summary>
public class ConfiguracaoNotificacaoAtualizarDto
{
    private const string Obrigatorio = "Informe todas as preferências de notificação.";
    private const string ForaDoLimite = "A antecedência deve ficar entre {1} e {2} dias.";

    /// <summary>Avisar sobre boletos a vencer.</summary>
    [Required(ErrorMessage = Obrigatorio)]
    public bool? NotificarBoletos { get; set; }

    /// <summary>Dias antes do vencimento, de 0 a 30. Zero avisa somente no dia.</summary>
    [Required(ErrorMessage = Obrigatorio)]
    [Range(ConfiguracaoNotificacao.AntecedenciaMinima, ConfiguracaoNotificacao.AntecedenciaMaxima, ErrorMessage = ForaDoLimite)]
    public int? DiasAntecedenciaBoletos { get; set; }

    /// <summary>Avisar sobre boletos vencidos.</summary>
    [Required(ErrorMessage = Obrigatorio)]
    public bool? NotificarBoletosVencidos { get; set; }

    /// <summary>Avisar sobre pagamentos de clientes que estão por vencer.</summary>
    [Required(ErrorMessage = Obrigatorio)]
    public bool? NotificarContasReceber { get; set; }

    /// <summary>Dias antes do vencimento, de 0 a 30. Zero avisa somente no dia.</summary>
    [Required(ErrorMessage = Obrigatorio)]
    [Range(ConfiguracaoNotificacao.AntecedenciaMinima, ConfiguracaoNotificacao.AntecedenciaMaxima, ErrorMessage = ForaDoLimite)]
    public int? DiasAntecedenciaContasReceber { get; set; }

    /// <summary>Avisar sobre pagamentos de clientes em atraso.</summary>
    [Required(ErrorMessage = Obrigatorio)]
    public bool? NotificarPagamentosAtrasados { get; set; }

    /// <summary>Avisar quando restarem poucas unidades.</summary>
    [Required(ErrorMessage = Obrigatorio)]
    public bool? NotificarEstoqueBaixo { get; set; }

    /// <summary>Avisar quando um produto acabar.</summary>
    [Required(ErrorMessage = Obrigatorio)]
    public bool? NotificarProdutosEsgotados { get; set; }

    /// <summary>Avisar no dia do aniversário dos clientes.</summary>
    [Required(ErrorMessage = Obrigatorio)]
    public bool? NotificarAniversarios { get; set; }

    /// <summary>Receber um resumo diário por e-mail com os avisos ligados.</summary>
    [Required(ErrorMessage = Obrigatorio)]
    public bool? ReceberResumoEmail { get; set; }
}
