using System.ComponentModel.DataAnnotations;
using MiniCrm.Api.Entities;

namespace MiniCrm.Api.Dtos;

public class AtendimentoCriarDto
{
    [Range(1, int.MaxValue, ErrorMessage = "O cliente deve ser informado.")]
    public int ClienteId { get; set; }

    [Required(ErrorMessage = "A descrição do atendimento é obrigatória.")]
    [StringLength(500, MinimumLength = 5, ErrorMessage = "A descrição deve ter entre 5 e 500 caracteres.")]
    public string Descricao { get; set; } = string.Empty;

    public DateTime? DataContato { get; set; }

    [EnumDataType(typeof(TipoContato), ErrorMessage = "Tipo de contato inválido. Use Telefone, Email ou Presencial.")]
    public TipoContato TipoContato { get; set; }

    [StringLength(1000, ErrorMessage = "As observações devem ter no máximo 1000 caracteres.")]
    public string? Observacoes { get; set; }
}
