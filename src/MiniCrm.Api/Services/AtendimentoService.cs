using Microsoft.EntityFrameworkCore;
using MiniCrm.Api.Data;
using MiniCrm.Api.Dtos;
using MiniCrm.Api.Entities;
using MiniCrm.Api.Exceptions;

namespace MiniCrm.Api.Services;

public class AtendimentoService : IAtendimentoService
{
    private readonly AppDbContext _contexto;

    public AtendimentoService(AppDbContext contexto)
    {
        _contexto = contexto;
    }

    public async Task<AtendimentoSaidaDto> RegistrarAsync(AtendimentoCriarDto dto)
    {
        if (!await _contexto.Clientes.AnyAsync(c => c.Id == dto.ClienteId))
            throw new RecursoNaoEncontradoException($"Cliente com id {dto.ClienteId} não foi encontrado.");

        var atendimento = new Atendimento
        {
            ClienteId = dto.ClienteId,
            Descricao = dto.Descricao.Trim(),
            DataContato = ValidarDataContato(dto.DataContato),
            TipoContato = dto.TipoContato,
            Observacoes = LimparTexto(dto.Observacoes)
        };

        _contexto.Atendimentos.Add(atendimento);
        await _contexto.SaveChangesAsync();

        return AtendimentoSaidaDto.De(atendimento);
    }

    public async Task<IReadOnlyList<AtendimentoSaidaDto>> ListarAsync()
    {
        var atendimentos = await _contexto.Atendimentos
            .AsNoTracking()
            .OrderByDescending(a => a.DataContato)
            .ToListAsync();

        return atendimentos.Select(AtendimentoSaidaDto.De).ToList();
    }

    public async Task<IReadOnlyList<AtendimentoSaidaDto>> ListarPorClienteAsync(int clienteId)
    {
        if (!await _contexto.Clientes.AnyAsync(c => c.Id == clienteId))
            throw new RecursoNaoEncontradoException($"Cliente com id {clienteId} não foi encontrado.");

        var atendimentos = await _contexto.Atendimentos
            .AsNoTracking()
            .Where(a => a.ClienteId == clienteId)
            .OrderByDescending(a => a.DataContato)
            .ToListAsync();

        return atendimentos.Select(AtendimentoSaidaDto.De).ToList();
    }

    public async Task<AtendimentoSaidaDto> ObterPorIdAsync(int id)
    {
        var atendimento = await _contexto.Atendimentos
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.Id == id);

        if (atendimento is null)
            throw AtendimentoNaoEncontrado(id);

        return AtendimentoSaidaDto.De(atendimento);
    }

    public async Task<AtendimentoSaidaDto> AtualizarAsync(int id, AtendimentoAtualizarDto dto)
    {
        var atendimento = await _contexto.Atendimentos.FirstOrDefaultAsync(a => a.Id == id);

        if (atendimento is null)
            throw AtendimentoNaoEncontrado(id);

        if (dto.DataContato.HasValue)
            atendimento.DataContato = ValidarDataContato(dto.DataContato);

        atendimento.Descricao = dto.Descricao.Trim();
        atendimento.TipoContato = dto.TipoContato;
        atendimento.Observacoes = LimparTexto(dto.Observacoes);

        await _contexto.SaveChangesAsync();

        return AtendimentoSaidaDto.De(atendimento);
    }

    public async Task ExcluirAsync(int id)
    {
        var atendimento = await _contexto.Atendimentos.FirstOrDefaultAsync(a => a.Id == id);

        if (atendimento is null)
            throw AtendimentoNaoEncontrado(id);

        _contexto.Atendimentos.Remove(atendimento);
        await _contexto.SaveChangesAsync();
    }

    private static DateTime ValidarDataContato(DateTime? data)
    {
        if (data is null)
            return DateTime.UtcNow;

        var dataUtc = data.Value.Kind == DateTimeKind.Unspecified
            ? DateTime.SpecifyKind(data.Value, DateTimeKind.Utc)
            : data.Value.ToUniversalTime();

        if (dataUtc > DateTime.UtcNow)
            throw new RegraDeNegocioException("A data do contato não pode estar no futuro.");

        return dataUtc;
    }

    private static string? LimparTexto(string? texto) =>
        string.IsNullOrWhiteSpace(texto) ? null : texto.Trim();

    private static RecursoNaoEncontradoException AtendimentoNaoEncontrado(int id) =>
        new($"Atendimento com id {id} não foi encontrado.");
}
