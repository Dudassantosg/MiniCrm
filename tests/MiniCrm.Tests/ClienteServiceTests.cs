using Microsoft.EntityFrameworkCore;
using MiniCrm.Api.Entities;
using MiniCrm.Api.Exceptions;
using MiniCrm.Api.Services;
using static MiniCrm.Tests.ContextoDeTeste;

namespace MiniCrm.Tests;

public class ClienteServiceTests
{
    [Fact]
    public async Task Criar_DadosValidos_SalvaClienteAtivoComDataDeCadastro()
    {
        using var contexto = CriarContexto();
        var servico = new ClienteService(contexto);
        var antes = DateTime.UtcNow;

        var resultado = await servico.CriarAsync(CriarClienteDto());

        var salvo = await contexto.Clientes.SingleAsync();
        Assert.Equal(resultado.Id, salvo.Id);
        Assert.Equal("Ana Souza", salvo.NomeCompleto);
        Assert.Equal(StatusCliente.Ativo, salvo.Status);
        Assert.True(salvo.DataCadastro >= antes);
    }

    [Fact]
    public async Task Criar_EmailComEspacosEMaiusculas_SalvaEmailNormalizado()
    {
        using var contexto = CriarContexto();
        var servico = new ClienteService(contexto);

        var resultado = await servico.CriarAsync(CriarClienteDto(email: "  Ana.Souza@Exemplo.COM "));

        Assert.Equal("ana.souza@exemplo.com", resultado.Email);
    }

    [Fact]
    public async Task Criar_EmailJaCadastrado_LancaConflitoENaoDuplica()
    {
        using var contexto = CriarContexto();
        var servico = new ClienteService(contexto);
        await servico.CriarAsync(CriarClienteDto(email: "ana@exemplo.com"));

        await Assert.ThrowsAsync<ConflitoException>(() =>
            servico.CriarAsync(CriarClienteDto(nome: "Outra Pessoa", email: "ANA@exemplo.com")));

        Assert.Equal(1, await contexto.Clientes.CountAsync());
    }

    [Fact]
    public async Task Listar_FiltraPorNomeSemDiferenciarMaiusculas()
    {
        using var contexto = CriarContexto();
        await InserirClienteAsync(contexto, "Ana Souza", "ana@exemplo.com");
        await InserirClienteAsync(contexto, "Bruno Lima", "bruno@exemplo.com");
        await InserirClienteAsync(contexto, "Mariana Costa", "mariana@exemplo.com");
        var servico = new ClienteService(contexto);

        var resultado = await servico.ListarAsync("ANA", null);

        Assert.Equal(new[] { "Ana Souza", "Mariana Costa" }, resultado.Select(c => c.NomeCompleto));
    }

    [Fact]
    public async Task Listar_FiltraPorStatus()
    {
        using var contexto = CriarContexto();
        await InserirClienteAsync(contexto, "Ana Souza", "ana@exemplo.com", StatusCliente.Ativo);
        await InserirClienteAsync(contexto, "Bruno Lima", "bruno@exemplo.com", StatusCliente.Inativo);
        var servico = new ClienteService(contexto);

        var inativos = await servico.ListarAsync(null, StatusCliente.Inativo);

        var cliente = Assert.Single(inativos);
        Assert.Equal("Bruno Lima", cliente.NomeCompleto);
    }

    [Fact]
    public async Task ObterPorId_ClienteInexistente_LancaNaoEncontrado()
    {
        using var contexto = CriarContexto();
        var servico = new ClienteService(contexto);

        await Assert.ThrowsAsync<RecursoNaoEncontradoException>(() => servico.ObterPorIdAsync(999));
    }

    [Fact]
    public async Task Atualizar_DadosValidos_AlteraCamposDoCliente()
    {
        using var contexto = CriarContexto();
        var existente = await InserirClienteAsync(contexto);
        var servico = new ClienteService(contexto);
        var dto = CriarClienteDto(nome: "Ana Souza Lima", email: "ana.lima@exemplo.com");
        dto.Status = StatusCliente.Inativo;

        var resultado = await servico.AtualizarAsync(existente.Id, dto);

        Assert.Equal("Ana Souza Lima", resultado.NomeCompleto);
        Assert.Equal("ana.lima@exemplo.com", resultado.Email);
        Assert.Equal(StatusCliente.Inativo, resultado.Status);
    }

    [Fact]
    public async Task Atualizar_SemInformarStatus_MantemStatusAtual()
    {
        using var contexto = CriarContexto();
        var existente = await InserirClienteAsync(contexto, status: StatusCliente.Inativo);
        var servico = new ClienteService(contexto);

        var resultado = await servico.AtualizarAsync(existente.Id, CriarClienteDto());

        Assert.Equal(StatusCliente.Inativo, resultado.Status);
    }

    [Fact]
    public async Task Atualizar_EmailDeOutroCliente_LancaConflito()
    {
        using var contexto = CriarContexto();
        await InserirClienteAsync(contexto, "Ana Souza", "ana@exemplo.com");
        var bruno = await InserirClienteAsync(contexto, "Bruno Lima", "bruno@exemplo.com");
        var servico = new ClienteService(contexto);

        await Assert.ThrowsAsync<ConflitoException>(() =>
            servico.AtualizarAsync(bruno.Id, CriarClienteDto(nome: "Bruno Lima", email: "ana@exemplo.com")));
    }

    [Fact]
    public async Task Atualizar_MantendoOProprioEmail_NaoLancaConflito()
    {
        using var contexto = CriarContexto();
        var ana = await InserirClienteAsync(contexto, "Ana Souza", "ana@exemplo.com");
        var servico = new ClienteService(contexto);

        var resultado = await servico.AtualizarAsync(ana.Id, CriarClienteDto(nome: "Ana S. Lima", email: "ana@exemplo.com"));

        Assert.Equal("Ana S. Lima", resultado.NomeCompleto);
    }

    [Fact]
    public async Task Atualizar_ClienteInexistente_LancaNaoEncontrado()
    {
        using var contexto = CriarContexto();
        var servico = new ClienteService(contexto);

        await Assert.ThrowsAsync<RecursoNaoEncontradoException>(() =>
            servico.AtualizarAsync(999, CriarClienteDto()));
    }

    [Fact]
    public async Task Excluir_ClienteSemAtendimentos_RemoveDoBanco()
    {
        using var contexto = CriarContexto();
        var cliente = await InserirClienteAsync(contexto);
        var servico = new ClienteService(contexto);

        await servico.ExcluirAsync(cliente.Id);

        Assert.Empty(await contexto.Clientes.ToListAsync());
    }

    [Fact]
    public async Task Excluir_ClienteComAtendimentos_LancaConflitoEMantemOCliente()
    {
        using var contexto = CriarContexto();
        var cliente = await InserirClienteAsync(contexto);
        await InserirAtendimentoAsync(contexto, cliente.Id, DateTime.UtcNow.AddDays(-2));
        var servico = new ClienteService(contexto);

        await Assert.ThrowsAsync<ConflitoException>(() => servico.ExcluirAsync(cliente.Id));

        Assert.Equal(1, await contexto.Clientes.CountAsync());
    }

    [Fact]
    public async Task ListarSemAtendimentoRecente_RetornaApenasAtivosComContatoAntigoOuSemContato()
    {
        using var contexto = CriarContexto();
        var semContato = await InserirClienteAsync(contexto, "Ana Sem Contato", "ana@exemplo.com");
        var contatoAntigo = await InserirClienteAsync(contexto, "Bruno Antigo", "bruno@exemplo.com");
        var contatoRecente = await InserirClienteAsync(contexto, "Carla Recente", "carla@exemplo.com");
        var inativo = await InserirClienteAsync(contexto, "Diego Inativo", "diego@exemplo.com", StatusCliente.Inativo);

        await InserirAtendimentoAsync(contexto, contatoAntigo.Id, DateTime.UtcNow.AddDays(-45));
        await InserirAtendimentoAsync(contexto, contatoAntigo.Id, DateTime.UtcNow.AddDays(-60));
        await InserirAtendimentoAsync(contexto, contatoRecente.Id, DateTime.UtcNow.AddDays(-5));
        var servico = new ClienteService(contexto);

        var resultado = await servico.ListarSemAtendimentoRecenteAsync(30);

        Assert.Equal(new[] { semContato.Id, contatoAntigo.Id }, resultado.Select(c => c.Id));
        Assert.Null(resultado.First(c => c.Id == semContato.Id).UltimoAtendimento);
        Assert.DoesNotContain(resultado, c => c.Id == inativo.Id);
    }

    [Fact]
    public async Task ListarQuantidadeDeAtendimentos_ContaAtendimentosDeCadaCliente()
    {
        using var contexto = CriarContexto();
        var ana = await InserirClienteAsync(contexto, "Ana Souza", "ana@exemplo.com");
        var bruno = await InserirClienteAsync(contexto, "Bruno Lima", "bruno@exemplo.com");
        await InserirAtendimentoAsync(contexto, ana.Id, DateTime.UtcNow.AddDays(-1));
        await InserirAtendimentoAsync(contexto, ana.Id, DateTime.UtcNow.AddDays(-2));
        await InserirAtendimentoAsync(contexto, ana.Id, DateTime.UtcNow.AddDays(-3));
        var servico = new ClienteService(contexto);

        var resultado = await servico.ListarQuantidadeDeAtendimentosAsync();

        Assert.Equal(3, resultado.Single(c => c.ClienteId == ana.Id).QuantidadeAtendimentos);
        Assert.Equal(0, resultado.Single(c => c.ClienteId == bruno.Id).QuantidadeAtendimentos);
    }
}
