using Microsoft.EntityFrameworkCore;
using MiniCrm.Api.Data;
using MiniCrm.Api.Dtos;
using MiniCrm.Api.Entities;

namespace MiniCrm.Tests;

internal static class ContextoDeTeste
{
    public static AppDbContext CriarContexto()
    {
        var opcoes = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new AppDbContext(opcoes);
    }

    public static ClienteEntradaDto CriarClienteDto(string nome = "Ana Souza", string email = "ana@exemplo.com") => new()
    {
        NomeCompleto = nome,
        Email = email,
        Telefone = "(61) 99999-0000",
        Empresa = "Empresa Exemplo"
    };

    public static async Task<Cliente> InserirClienteAsync(
        AppDbContext contexto,
        string nome = "Ana Souza",
        string email = "ana@exemplo.com",
        StatusCliente status = StatusCliente.Ativo)
    {
        var cliente = new Cliente
        {
            NomeCompleto = nome,
            Email = email,
            Telefone = "(61) 99999-0000",
            Status = status,
            DataCadastro = DateTime.UtcNow
        };

        contexto.Clientes.Add(cliente);
        await contexto.SaveChangesAsync();
        return cliente;
    }

    public static async Task<Atendimento> InserirAtendimentoAsync(
        AppDbContext contexto,
        int clienteId,
        DateTime dataContato,
        string descricao = "Contato de acompanhamento")
    {
        var atendimento = new Atendimento
        {
            ClienteId = clienteId,
            Descricao = descricao,
            DataContato = dataContato,
            TipoContato = TipoContato.Telefone
        };

        contexto.Atendimentos.Add(atendimento);
        await contexto.SaveChangesAsync();
        return atendimento;
    }
}
