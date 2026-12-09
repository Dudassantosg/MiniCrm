using MiniCrm.Api.Entities;

namespace MiniCrm.Api.Dtos;

public class AtendimentoSaidaDto
{
    public int Id { get; set; }
    public int ClienteId { get; set; }
    public string Descricao { get; set; } = string.Empty;
    public DateTime DataContato { get; set; }
    public TipoContato TipoContato { get; set; }
    public string? Observacoes { get; set; }

    public static AtendimentoSaidaDto De(Atendimento atendimento) => new()
    {
        Id = atendimento.Id,
        ClienteId = atendimento.ClienteId,
        Descricao = atendimento.Descricao,
        DataContato = DataUtc.Marcar(atendimento.DataContato),
        TipoContato = atendimento.TipoContato,
        Observacoes = atendimento.Observacoes
    };
}
