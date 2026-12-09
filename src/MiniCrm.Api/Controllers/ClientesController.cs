using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using MiniCrm.Api.Dtos;
using MiniCrm.Api.Entities;
using MiniCrm.Api.Services;

namespace MiniCrm.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class ClientesController : ControllerBase
{
    private readonly IClienteService _clienteService;

    public ClientesController(IClienteService clienteService)
    {
        _clienteService = clienteService;
    }

    [HttpPost]
    [ProducesResponseType(typeof(ClienteSaidaDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ClienteSaidaDto>> Criar([FromBody] ClienteEntradaDto dto)
    {
        var cliente = await _clienteService.CriarAsync(dto);
        return CreatedAtAction(nameof(ObterPorId), new { id = cliente.Id }, cliente);
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<ClienteSaidaDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<ClienteSaidaDto>>> Listar(
        [FromQuery] string? nome,
        [FromQuery] StatusCliente? status)
    {
        return Ok(await _clienteService.ListarAsync(nome, status));
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ClienteSaidaDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ClienteSaidaDto>> ObterPorId(int id)
    {
        return Ok(await _clienteService.ObterPorIdAsync(id));
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(ClienteSaidaDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ClienteSaidaDto>> Atualizar(int id, [FromBody] ClienteEntradaDto dto)
    {
        return Ok(await _clienteService.AtualizarAsync(id, dto));
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Excluir(int id)
    {
        await _clienteService.ExcluirAsync(id);
        return NoContent();
    }

    [HttpGet("sem-atendimento-recente")]
    [ProducesResponseType(typeof(IReadOnlyList<ClienteSemAtendimentoDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<IReadOnlyList<ClienteSemAtendimentoDto>>> ListarSemAtendimentoRecente(
        [FromQuery][Range(1, 3650, ErrorMessage = "O período deve estar entre 1 e 3650 dias.")] int dias = 30)
    {
        return Ok(await _clienteService.ListarSemAtendimentoRecenteAsync(dias));
    }

    [HttpGet("quantidade-de-atendimentos")]
    [ProducesResponseType(typeof(IReadOnlyList<ClienteQuantidadeAtendimentosDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<ClienteQuantidadeAtendimentosDto>>> ListarQuantidadeDeAtendimentos()
    {
        return Ok(await _clienteService.ListarQuantidadeDeAtendimentosAsync());
    }
}
