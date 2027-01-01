using SistemaPerfumaria.API.Enumeracoes;

namespace SistemaPerfumaria.API.Entidades;

/// <summary>
/// Preferências de aviso da conta, uma por usuário. Os valores iniciais são o padrão do sistema
/// e valem também para quem nunca abriu a tela de configurações.
/// </summary>
public class ConfiguracaoNotificacao : EntidadeDeUsuarioBase
{
    /// <summary>Zero avisa somente no dia do vencimento.</summary>
    public const int AntecedenciaMinima = 0;
    public const int AntecedenciaMaxima = 30;

    public bool NotificarBoletos { get; set; } = true;
    public int DiasAntecedenciaBoletos { get; set; } = 3;
    public bool NotificarBoletosVencidos { get; set; } = true;
    public bool NotificarContasReceber { get; set; } = true;
    public int DiasAntecedenciaContasReceber { get; set; } = 3;
    public bool NotificarPagamentosAtrasados { get; set; } = true;
    public bool NotificarEstoqueBaixo { get; set; } = true;
    public bool NotificarProdutosEsgotados { get; set; } = true;
    public bool NotificarAniversarios { get; set; } = true;

    /// <summary>Resumo diário por e-mail com os avisos ligados acima.</summary>
    public bool ReceberResumoEmail { get; set; } = true;
    public DateTime AtualizadoEm { get; set; }

    public bool Notifica(TipoNotificacao tipo) => tipo switch
    {
        TipoNotificacao.BoletoAVencer => NotificarBoletos,
        TipoNotificacao.BoletoVencido => NotificarBoletosVencidos,
        TipoNotificacao.ClienteAPagar => NotificarContasReceber,
        TipoNotificacao.PagamentoAtrasado => NotificarPagamentosAtrasados,
        TipoNotificacao.EstoqueBaixo => NotificarEstoqueBaixo,
        TipoNotificacao.ProdutoEsgotado => NotificarProdutosEsgotados,
        TipoNotificacao.AniversarioCliente => NotificarAniversarios,
        _ => true
    };

    public void CopiarPreferencias(ConfiguracaoNotificacao origem)
    {
        NotificarBoletos = origem.NotificarBoletos;
        DiasAntecedenciaBoletos = origem.DiasAntecedenciaBoletos;
        NotificarBoletosVencidos = origem.NotificarBoletosVencidos;
        NotificarContasReceber = origem.NotificarContasReceber;
        DiasAntecedenciaContasReceber = origem.DiasAntecedenciaContasReceber;
        NotificarPagamentosAtrasados = origem.NotificarPagamentosAtrasados;
        NotificarEstoqueBaixo = origem.NotificarEstoqueBaixo;
        NotificarProdutosEsgotados = origem.NotificarProdutosEsgotados;
        NotificarAniversarios = origem.NotificarAniversarios;
        ReceberResumoEmail = origem.ReceberResumoEmail;
    }
}
