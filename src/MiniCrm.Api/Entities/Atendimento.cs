namespace MiniCrm.Api.Entities;

public class Atendimento
{
    public int Id { get; set; }
    public int ClienteId { get; set; }
    public string Descricao { get; set; } = string.Empty;
    public DateTime DataContato { get; set; }
    public TipoContato TipoContato { get; set; }
    public string? Observacoes { get; set; }

    public Cliente Cliente { get; set; } = null!;
}
