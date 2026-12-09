namespace MiniCrm.Api.Entities;

public class Cliente
{
    public int Id { get; set; }
    public string NomeCompleto { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Telefone { get; set; } = string.Empty;
    public string? Empresa { get; set; }
    public StatusCliente Status { get; set; } = StatusCliente.Ativo;
    public DateTime DataCadastro { get; set; }

    public ICollection<Atendimento> Atendimentos { get; set; } = new List<Atendimento>();
}
