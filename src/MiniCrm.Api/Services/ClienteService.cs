using Microsoft.EntityFrameworkCore;
using MiniCrm.Api.Data;
using MiniCrm.Api.Dtos;
using MiniCrm.Api.Entities;
using MiniCrm.Api.Exceptions;

namespace MiniCrm.Api.Services;

public class ClienteService : IClienteService
{
    private readonly AppDbContext _contexto;

    public ClienteService(AppDbContext contexto)
    {
        _contexto = contexto;
    }

    public async Task<ClienteSaidaDto> CriarAsync(ClienteEntradaDto dto)
    {
        var email = NormalizarEmail(dto.Email);

        if (await _contexto.Clientes.AnyAsync(c => c.Email == email))
            throw new ConflitoException("Já existe um cliente cadastrado com este e-mail.");

        var cliente = new Cliente
        {
            NomeCompleto = dto.NomeCompleto.Trim(),
            Email = email,
            Telefone = dto.Telefone.Trim(),
            Empresa = LimparTexto(dto.Empresa),
            Status = dto.Status ?? StatusCliente.Ativo,
            DataCadastro = DateTime.UtcNow
        };

        _contexto.Clientes.Add(cliente);
        await _contexto.SaveChangesAsync();

        return ClienteSaidaDto.De(cliente);
    }

    public async Task<IReadOnlyList<ClienteSaidaDto>> ListarAsync(string? nome, StatusCliente? status)
    {
        var consulta = _contexto.Clientes.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(nome))
        {
            var termo = nome.Trim().ToLower();
            consulta = consulta.Where(c => c.NomeCompleto.ToLower().Contains(termo));
        }

        if (status.HasValue)
        {
            var statusFiltro = status.Value;
            consulta = consulta.Where(c => c.Status == statusFiltro);
        }

        var clientes = await consulta.OrderBy(c => c.NomeCompleto).ToListAsync();

        return clientes.Select(ClienteSaidaDto.De).ToList();
    }

    public async Task<ClienteSaidaDto> ObterPorIdAsync(int id)
    {
        var cliente = await _contexto.Clientes
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id);

        if (cliente is null)
            throw ClienteNaoEncontrado(id);

        return ClienteSaidaDto.De(cliente);
    }

    public async Task<ClienteSaidaDto> AtualizarAsync(int id, ClienteEntradaDto dto)
    {
        var cliente = await _contexto.Clientes.FirstOrDefaultAsync(c => c.Id == id);

        if (cliente is null)
            throw ClienteNaoEncontrado(id);

        var email = NormalizarEmail(dto.Email);

        if (await _contexto.Clientes.AnyAsync(c => c.Id != id && c.Email == email))
            throw new ConflitoException("Já existe outro cliente cadastrado com este e-mail.");

        cliente.NomeCompleto = dto.NomeCompleto.Trim();
        cliente.Email = email;
        cliente.Telefone = dto.Telefone.Trim();
        cliente.Empresa = LimparTexto(dto.Empresa);
        cliente.Status = dto.Status ?? cliente.Status;

        await _contexto.SaveChangesAsync();

        return ClienteSaidaDto.De(cliente);
    }

    public async Task ExcluirAsync(int id)
    {
        var cliente = await _contexto.Clientes.FirstOrDefaultAsync(c => c.Id == id);

        if (cliente is null)
            throw ClienteNaoEncontrado(id);

        if (await _contexto.Atendimentos.AnyAsync(a => a.ClienteId == id))
            throw new ConflitoException(
                "O cliente possui atendimentos registrados e não pode ser excluído. Marque-o como inativo.");

        _contexto.Clientes.Remove(cliente);
        await _contexto.SaveChangesAsync();
    }

    public async Task<IReadOnlyList<ClienteSemAtendimentoDto>> ListarSemAtendimentoRecenteAsync(int dias)
    {
        var limite = DateTime.UtcNow.AddDays(-dias);

        var resultado = await _contexto.Clientes
            .AsNoTracking()
            .Where(c => c.Status == StatusCliente.Ativo)
            .Select(c => new
            {
                Cliente = c,
                UltimoAtendimento = c.Atendimentos.Max(a => (DateTime?)a.DataContato)
            })
            .Where(x => x.UltimoAtendimento == null || x.UltimoAtendimento < limite)
            .OrderBy(x => x.Cliente.NomeCompleto)
            .ToListAsync();

        return resultado
            .Select(x => new ClienteSemAtendimentoDto
            {
                Id = x.Cliente.Id,
                NomeCompleto = x.Cliente.NomeCompleto,
                Email = x.Cliente.Email,
                Telefone = x.Cliente.Telefone,
                UltimoAtendimento = DataUtc.Marcar(x.UltimoAtendimento)
            })
            .ToList();
    }

    public async Task<IReadOnlyList<ClienteQuantidadeAtendimentosDto>> ListarQuantidadeDeAtendimentosAsync()
    {
        return await _contexto.Clientes
            .AsNoTracking()
            .OrderBy(c => c.NomeCompleto)
            .Select(c => new ClienteQuantidadeAtendimentosDto
            {
                ClienteId = c.Id,
                NomeCompleto = c.NomeCompleto,
                QuantidadeAtendimentos = c.Atendimentos.Count
            })
            .ToListAsync();
    }

    private static string NormalizarEmail(string email) => email.Trim().ToLowerInvariant();

    private static string? LimparTexto(string? texto) =>
        string.IsNullOrWhiteSpace(texto) ? null : texto.Trim();

    private static RecursoNaoEncontradoException ClienteNaoEncontrado(int id) =>
        new($"Cliente com id {id} não foi encontrado.");
}
