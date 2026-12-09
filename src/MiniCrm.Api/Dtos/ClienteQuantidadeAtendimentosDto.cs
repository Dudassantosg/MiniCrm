namespace MiniCrm.Api.Dtos;

public class ClienteQuantidadeAtendimentosDto
{
    public int ClienteId { get; set; }
    public string NomeCompleto { get; set; } = string.Empty;
    public int QuantidadeAtendimentos { get; set; }
}
