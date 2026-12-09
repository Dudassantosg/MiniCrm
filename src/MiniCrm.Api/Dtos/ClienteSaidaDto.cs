using MiniCrm.Api.Entities;

namespace MiniCrm.Api.Dtos;

public class ClienteSaidaDto
{
    public int Id { get; set; }
    public string NomeCompleto { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Telefone { get; set; } = string.Empty;
    public string? Empresa { get; set; }
    public StatusCliente Status { get; set; }
    public DateTime DataCadastro { get; set; }

    public static ClienteSaidaDto De(Cliente cliente) => new()
    {
        Id = cliente.Id,
        NomeCompleto = cliente.NomeCompleto,
        Email = cliente.Email,
        Telefone = cliente.Telefone,
        Empresa = cliente.Empresa,
        Status = cliente.Status,
        DataCadastro = DataUtc.Marcar(cliente.DataCadastro)
    };
}
