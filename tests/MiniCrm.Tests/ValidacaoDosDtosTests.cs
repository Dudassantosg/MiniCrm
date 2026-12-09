using System.ComponentModel.DataAnnotations;
using MiniCrm.Api.Dtos;
using MiniCrm.Api.Entities;
using static MiniCrm.Tests.ContextoDeTeste;

namespace MiniCrm.Tests;

public class ValidacaoDosDtosTests
{
    private static List<ValidationResult> Validar(object dto)
    {
        var erros = new List<ValidationResult>();
        Validator.TryValidateObject(dto, new ValidationContext(dto), erros, validateAllProperties: true);
        return erros;
    }

    private static bool TemErroNoCampo(List<ValidationResult> erros, string campo) =>
        erros.Any(e => e.MemberNames.Contains(campo));

    [Fact]
    public void Cliente_DadosCompletos_NaoGeraErros()
    {
        Assert.Empty(Validar(CriarClienteDto()));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("Al")]
    public void Cliente_NomeVazioOuMuitoCurto_GeraErroNoNome(string nome)
    {
        var erros = Validar(CriarClienteDto(nome: nome));

        Assert.True(TemErroNoCampo(erros, nameof(ClienteEntradaDto.NomeCompleto)));
    }

    [Theory]
    [InlineData("")]
    [InlineData("sem-arroba.com")]
    [InlineData("ana@")]
    public void Cliente_EmailVazioOuInvalido_GeraErroNoEmail(string email)
    {
        var erros = Validar(CriarClienteDto(email: email));

        Assert.True(TemErroNoCampo(erros, nameof(ClienteEntradaDto.Email)));
    }

    [Theory]
    [InlineData("")]
    [InlineData("abc")]
    [InlineData("telefone-invalido")]
    public void Cliente_TelefoneVazioOuInvalido_GeraErroNoTelefone(string telefone)
    {
        var dto = CriarClienteDto();
        dto.Telefone = telefone;

        var erros = Validar(dto);

        Assert.True(TemErroNoCampo(erros, nameof(ClienteEntradaDto.Telefone)));
    }

    [Fact]
    public void Cliente_StatusForaDoEnum_GeraErroNoStatus()
    {
        var dto = CriarClienteDto();
        dto.Status = (StatusCliente)99;

        var erros = Validar(dto);

        Assert.True(TemErroNoCampo(erros, nameof(ClienteEntradaDto.Status)));
    }

    [Fact]
    public void Atendimento_DadosCompletos_NaoGeraErros()
    {
        var dto = new AtendimentoCriarDto
        {
            ClienteId = 1,
            Descricao = "Ligação para apresentar a proposta.",
            TipoContato = TipoContato.Telefone
        };

        Assert.Empty(Validar(dto));
    }

    [Fact]
    public void Atendimento_SemDescricaoESemTipoDeContato_GeraErrosNosDoisCampos()
    {
        var dto = new AtendimentoCriarDto { ClienteId = 1 };

        var erros = Validar(dto);

        Assert.True(TemErroNoCampo(erros, nameof(AtendimentoCriarDto.Descricao)));
        Assert.True(TemErroNoCampo(erros, nameof(AtendimentoCriarDto.TipoContato)));
    }

    [Fact]
    public void Atendimento_SemCliente_GeraErroNoClienteId()
    {
        var dto = new AtendimentoCriarDto
        {
            Descricao = "Ligação para apresentar a proposta.",
            TipoContato = TipoContato.Telefone
        };

        var erros = Validar(dto);

        Assert.True(TemErroNoCampo(erros, nameof(AtendimentoCriarDto.ClienteId)));
    }
}
