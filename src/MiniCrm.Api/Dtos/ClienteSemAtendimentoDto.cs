namespace MiniCrm.Api.Dtos;

public class ClienteSemAtendimentoDto
{
    public int Id { get; set; }
    public string NomeCompleto { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Telefone { get; set; } = string.Empty;
    public DateTime? UltimoAtendimento { get; set; }
}
