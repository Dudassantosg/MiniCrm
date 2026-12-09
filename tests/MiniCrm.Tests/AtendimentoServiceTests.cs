using Microsoft.EntityFrameworkCore;
using MiniCrm.Api.Dtos;
using MiniCrm.Api.Entities;
using MiniCrm.Api.Exceptions;
using MiniCrm.Api.Services;
using static MiniCrm.Tests.ContextoDeTeste;

namespace MiniCrm.Tests;

public class AtendimentoServiceTests
{
    private static AtendimentoCriarDto CriarAtendimentoDto(int clienteId, DateTime? data = null) => new()
    {
        ClienteId = clienteId,
        Descricao = "Cliente pediu retorno sobre a proposta.",
        DataContato = data,
        TipoContato = TipoContato.Email,
        Observacoes = "Enviar material atualizado."
    };

    [Fact]
    public async Task Registrar_ClienteExistente_SalvaAtendimentoVinculadoAoCliente()
    {
        using var contexto = CriarContexto();
        var cliente = await InserirClienteAsync(contexto);
        var servico = new AtendimentoService(contexto);
        var data = DateTime.UtcNow.AddDays(-1);

        var resultado = await servico.RegistrarAsync(CriarAtendimentoDto(cliente.Id, data));

        var salvo = await contexto.Atendimentos.SingleAsync();
        Assert.Equal(resultado.Id, salvo.Id);
        Assert.Equal(cliente.Id, salvo.ClienteId);
        Assert.Equal(TipoContato.Email, salvo.TipoContato);
        Assert.Equal(data, salvo.DataContato);
    }

    [Fact]
    public async Task Registrar_ClienteInexistente_LancaNaoEncontradoENaoSalva()
    {
        using var contexto = CriarContexto();
        var servico = new AtendimentoService(contexto);

        await Assert.ThrowsAsync<RecursoNaoEncontradoException>(() =>
            servico.RegistrarAsync(CriarAtendimentoDto(clienteId: 999)));

        Assert.Empty(await contexto.Atendimentos.ToListAsync());
    }

    [Fact]
    public async Task Registrar_DataNoFuturo_LancaRegraDeNegocio()
    {
        using var contexto = CriarContexto();
        var cliente = await InserirClienteAsync(contexto);
        var servico = new AtendimentoService(contexto);

        await Assert.ThrowsAsync<RegraDeNegocioException>(() =>
            servico.RegistrarAsync(CriarAtendimentoDto(cliente.Id, DateTime.UtcNow.AddDays(2))));
    }

    [Fact]
    public async Task Registrar_SemDataDeContato_UsaDataAtual()
    {
        using var contexto = CriarContexto();
        var cliente = await InserirClienteAsync(contexto);
        var servico = new AtendimentoService(contexto);
        var antes = DateTime.UtcNow;

        var resultado = await servico.RegistrarAsync(CriarAtendimentoDto(cliente.Id));

        Assert.True(resultado.DataContato >= antes);
        Assert.True(resultado.DataContato <= DateTime.UtcNow);
    }

    [Fact]
    public async Task ListarPorCliente_RetornaApenasDoClienteDaMaisRecenteParaAMaisAntiga()
    {
        using var contexto = CriarContexto();
        var ana = await InserirClienteAsync(contexto, "Ana Souza", "ana@exemplo.com");
        var bruno = await InserirClienteAsync(contexto, "Bruno Lima", "bruno@exemplo.com");
        var antigo = await InserirAtendimentoAsync(contexto, ana.Id, DateTime.UtcNow.AddDays(-10));
        var recente = await InserirAtendimentoAsync(contexto, ana.Id, DateTime.UtcNow.AddDays(-1));
        await InserirAtendimentoAsync(contexto, bruno.Id, DateTime.UtcNow.AddDays(-3));
        var servico = new AtendimentoService(contexto);

        var historico = await servico.ListarPorClienteAsync(ana.Id);

        Assert.Equal(new[] { recente.Id, antigo.Id }, historico.Select(a => a.Id));
        Assert.All(historico, a => Assert.Equal(ana.Id, a.ClienteId));
    }

    [Fact]
    public async Task ListarPorCliente_ClienteInexistente_LancaNaoEncontrado()
    {
        using var contexto = CriarContexto();
        var servico = new AtendimentoService(contexto);

        await Assert.ThrowsAsync<RecursoNaoEncontradoException>(() => servico.ListarPorClienteAsync(999));
    }

    [Fact]
    public async Task Listar_RetornaAtendimentosDeTodosOsClientes()
    {
        using var contexto = CriarContexto();
        var ana = await InserirClienteAsync(contexto, "Ana Souza", "ana@exemplo.com");
        var bruno = await InserirClienteAsync(contexto, "Bruno Lima", "bruno@exemplo.com");
        await InserirAtendimentoAsync(contexto, ana.Id, DateTime.UtcNow.AddDays(-2));
        await InserirAtendimentoAsync(contexto, bruno.Id, DateTime.UtcNow.AddDays(-1));
        var servico = new AtendimentoService(contexto);

        var todos = await servico.ListarAsync();

        Assert.Equal(2, todos.Count);
    }

    [Fact]
    public async Task Atualizar_AlteraDadosMasMantemOClienteOriginal()
    {
        using var contexto = CriarContexto();
        var cliente = await InserirClienteAsync(contexto);
        var atendimento = await InserirAtendimentoAsync(contexto, cliente.Id, DateTime.UtcNow.AddDays(-4));
        var servico = new AtendimentoService(contexto);
        var dto = new AtendimentoAtualizarDto
        {
            Descricao = "Reunião presencial para fechar o contrato.",
            TipoContato = TipoContato.Presencial,
            Observacoes = "Levar proposta impressa."
        };

        var resultado = await servico.AtualizarAsync(atendimento.Id, dto);

        Assert.Equal(cliente.Id, resultado.ClienteId);
        Assert.Equal("Reunião presencial para fechar o contrato.", resultado.Descricao);
        Assert.Equal(TipoContato.Presencial, resultado.TipoContato);
        Assert.Equal(atendimento.DataContato, resultado.DataContato);
    }

    [Fact]
    public async Task Atualizar_DataNoFuturo_LancaRegraDeNegocio()
    {
        using var contexto = CriarContexto();
        var cliente = await InserirClienteAsync(contexto);
        var atendimento = await InserirAtendimentoAsync(contexto, cliente.Id, DateTime.UtcNow.AddDays(-1));
        var servico = new AtendimentoService(contexto);
        var dto = new AtendimentoAtualizarDto
        {
            Descricao = "Descrição válida para o teste.",
            DataContato = DateTime.UtcNow.AddDays(5),
            TipoContato = TipoContato.Telefone
        };

        await Assert.ThrowsAsync<RegraDeNegocioException>(() => servico.AtualizarAsync(atendimento.Id, dto));
    }

    [Fact]
    public async Task Excluir_AtendimentoExistente_RemoveSomenteEsseAtendimento()
    {
        using var contexto = CriarContexto();
        var cliente = await InserirClienteAsync(contexto);
        var alvo = await InserirAtendimentoAsync(contexto, cliente.Id, DateTime.UtcNow.AddDays(-3));
        var outro = await InserirAtendimentoAsync(contexto, cliente.Id, DateTime.UtcNow.AddDays(-2));
        var servico = new AtendimentoService(contexto);

        await servico.ExcluirAsync(alvo.Id);

        var restante = await contexto.Atendimentos.SingleAsync();
        Assert.Equal(outro.Id, restante.Id);
    }

    [Fact]
    public async Task Excluir_AtendimentoInexistente_LancaNaoEncontrado()
    {
        using var contexto = CriarContexto();
        var servico = new AtendimentoService(contexto);

        await Assert.ThrowsAsync<RecursoNaoEncontradoException>(() => servico.ExcluirAsync(999));
    }
}
