using MiniCrm.Api.Dtos;

namespace MiniCrm.Api.Services;

public interface IAtendimentoService
{
    Task<AtendimentoSaidaDto> RegistrarAsync(AtendimentoCriarDto dto);
    Task<IReadOnlyList<AtendimentoSaidaDto>> ListarAsync();
    Task<IReadOnlyList<AtendimentoSaidaDto>> ListarPorClienteAsync(int clienteId);
    Task<AtendimentoSaidaDto> ObterPorIdAsync(int id);
    Task<AtendimentoSaidaDto> AtualizarAsync(int id, AtendimentoAtualizarDto dto);
    Task ExcluirAsync(int id);
}
