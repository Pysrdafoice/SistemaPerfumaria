using SistemaPerfumaria.API.Enumeracoes;

namespace SistemaPerfumaria.API.Entidades;

/// <summary>
/// Um processamento dos resumos diários de todas as contas. Guarda só totais e motivos, sem dado de nenhuma
/// conta, por isso não pertence a um usuário. Instantes em UTC.
/// </summary>
public class ExecucaoResumo : EntidadeBase
{
    public OrigemExecucao Origem { get; set; }

    /// <summary>Dia do resumo, no horário de Brasília.</summary>
    public DateOnly DataReferencia { get; set; }
    public DateTime InicioEm { get; set; }
    public DateTime FimEm { get; set; }
    public int Usuarios { get; set; }

    /// <summary>Aceitos pelo Brevo. Não quer dizer entregues.</summary>
    public int Enviados { get; set; }
    public int Simulados { get; set; }
    public int Falhas { get; set; }

    /// <summary>Contas sem nada a enviar: sem avisos, opção desligada, já atendidas hoje ou fora da lista autorizada.</summary>
    public int Ignorados { get; set; }
    public string? Motivos { get; set; }
}
