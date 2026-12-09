using MiniCrm.Api.Dtos;
using MiniCrm.Api.Entities;

namespace MiniCrm.Api.Services;

public interface IClienteService
{
    Task<ClienteSaidaDto> CriarAsync(ClienteEntradaDto dto);
    Task<IReadOnlyList<ClienteSaidaDto>> ListarAsync(string? nome, StatusCliente? status);
    Task<ClienteSaidaDto> ObterPorIdAsync(int id);
    Task<ClienteSaidaDto> AtualizarAsync(int id, ClienteEntradaDto dto);
    Task ExcluirAsync(int id);
    Task<IReadOnlyList<ClienteSemAtendimentoDto>> ListarSemAtendimentoRecenteAsync(int dias);
    Task<IReadOnlyList<ClienteQuantidadeAtendimentosDto>> ListarQuantidadeDeAtendimentosAsync();
}
