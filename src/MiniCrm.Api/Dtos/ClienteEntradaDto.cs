using System.ComponentModel.DataAnnotations;
using MiniCrm.Api.Entities;

namespace MiniCrm.Api.Dtos;

public class ClienteEntradaDto
{
    [Required(ErrorMessage = "O nome completo é obrigatório.")]
    [StringLength(150, MinimumLength = 3, ErrorMessage = "O nome completo deve ter entre 3 e 150 caracteres.")]
    public string NomeCompleto { get; set; } = string.Empty;

    [Required(ErrorMessage = "O e-mail é obrigatório.")]
    [EmailAddress(ErrorMessage = "O e-mail informado não é válido.")]
    [StringLength(150, ErrorMessage = "O e-mail deve ter no máximo 150 caracteres.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "O telefone é obrigatório.")]
    [RegularExpression(@"^[0-9()+\-\s]{8,20}$", ErrorMessage = "O telefone deve ter de 8 a 20 caracteres, usando apenas números, espaços e os símbolos ( ) + -.")]
    public string Telefone { get; set; } = string.Empty;

    [StringLength(100, ErrorMessage = "O nome da empresa deve ter no máximo 100 caracteres.")]
    public string? Empresa { get; set; }

    [EnumDataType(typeof(StatusCliente), ErrorMessage = "Status inválido. Use Ativo ou Inativo.")]
    public StatusCliente? Status { get; set; }
}
