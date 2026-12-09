using SistemaPerfumaria.API.DTOs;
using SistemaPerfumaria.API.Interfaces;
using SistemaPerfumaria.API.Entidades;
using SistemaPerfumaria.API.Enumeracoes;
using SistemaPerfumaria.API.Mapeamentos;
namespace SistemaPerfumaria.API.Servicos;

public class ClienteServico : IClienteServico
{
    private readonly IClienteRepositorio _clientes;
    private readonly IVendaRepositorio _vendas;
    private readonly IAuditoriaServico _auditoria;
    private readonly IUnidadeDeTrabalho _unidadeDeTrabalho;

    public ClienteServico(
        IClienteRepositorio clientes,
        IVendaRepositorio vendas,
        IAuditoriaServico auditoria,
        IUnidadeDeTrabalho unidadeDeTrabalho)
    {
        _clientes = clientes;
        _vendas = vendas;
        _auditoria = auditoria;
        _unidadeDeTrabalho = unidadeDeTrabalho;
    }

    public async Task<List<ClienteDto>> ListarAsync(string? busca)
    {
        var clientes = await _clientes.ListarAsync(busca);
        return clientes.Select(c => c.ParaDto()).ToList();
    }

    public async Task<ClienteDto> ObterPorIdAsync(int id)
    {
        var cliente = await ObterOuFalharAsync(id);
        return cliente.ParaDto();
    }

    public async Task<ClienteDto> CriarAsync(ClienteSalvarDto dto)
    {
        var cliente = new Cliente();
        Preencher(cliente, dto);

        _clientes.Adicionar(cliente);
        await _unidadeDeTrabalho.SalvarAsync();

        return cliente.ParaDto();
    }

    public async Task<ClienteDto> AtualizarAsync(int id, ClienteSalvarDto dto)
    {
        var cliente = await ObterOuFalharAsync(id);
        var nivelAnterior = cliente.Nivel;

        Preencher(cliente, dto);

        if (nivelAnterior != cliente.Nivel)
            _auditoria.Registrar(
                AcaoAuditoria.AlteracaoNivelCliente,
                nameof(Cliente),
                cliente.Id,
                $"Nível do cliente alterado de {nivelAnterior} para {cliente.Nivel}.");

        await _unidadeDeTrabalho.SalvarAsync();

        return cliente.ParaDto();
    }

    public async Task ExcluirAsync(int id)
    {
        var cliente = await ObterOuFalharAsync(id);

        if (await _vendas.ClientePossuiVendasAsync(id))
            throw new InvalidOperationException(
                "Este cliente possui vendas registradas e não pode ser excluído. Desative-o.");

        _auditoria.Registrar(
            AcaoAuditoria.ExclusaoCliente, nameof(Cliente), id, "Cliente excluído.");

        _clientes.Remover(cliente);
        await _unidadeDeTrabalho.SalvarAsync();
    }

    private static void Preencher(Cliente cliente, ClienteSalvarDto dto)
    {
        cliente.Nome = dto.Nome.Trim();
        cliente.Telefone = NormalizarTelefone(dto.Telefone);
        cliente.Email = string.IsNullOrWhiteSpace(dto.Email) ? null : dto.Email.Trim().ToLowerInvariant();
        cliente.Nivel = dto.Nivel;
        cliente.Ativo = dto.Ativo;
        cliente.Observacao = string.IsNullOrWhiteSpace(dto.Observacao) ? null : dto.Observacao.Trim();
    }

    // Guarda só os dígitos (DDD + número, com ou sem 55 do país).
    private static string NormalizarTelefone(string telefone)
    {
        var digitos = new string(telefone.Where(char.IsDigit).ToArray());

        if (digitos.Length is < 10 or > 13)
            throw new InvalidOperationException("Telefone inválido. Informe o DDD e o número.");

        return digitos;
    }

    private async Task<Cliente> ObterOuFalharAsync(int id) =>
        await _clientes.ObterPorIdAsync(id)
        ?? throw new InvalidOperationException($"Cliente {id} não encontrado.");
}
