using Microsoft.AspNetCore.Mvc;
using MiniCrm.Api.Dtos;
using MiniCrm.Api.Services;

namespace MiniCrm.Api.Controllers;

[ApiController]
[Produces("application/json")]
public class AtendimentosController : ControllerBase
{
    private readonly IAtendimentoService _atendimentoService;

    public AtendimentosController(IAtendimentoService atendimentoService)
    {
        _atendimentoService = atendimentoService;
    }

    [HttpPost("api/atendimentos")]
    [ProducesResponseType(typeof(AtendimentoSaidaDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<AtendimentoSaidaDto>> Registrar([FromBody] AtendimentoCriarDto dto)
    {
        var atendimento = await _atendimentoService.RegistrarAsync(dto);
        return CreatedAtAction(nameof(ObterPorId), new { id = atendimento.Id }, atendimento);
    }

    [HttpGet("api/atendimentos")]
    [ProducesResponseType(typeof(IReadOnlyList<AtendimentoSaidaDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<AtendimentoSaidaDto>>> Listar()
    {
        return Ok(await _atendimentoService.ListarAsync());
    }

    [HttpGet("api/atendimentos/{id:int}")]
    [ProducesResponseType(typeof(AtendimentoSaidaDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AtendimentoSaidaDto>> ObterPorId(int id)
    {
        return Ok(await _atendimentoService.ObterPorIdAsync(id));
    }

    [HttpGet("api/clientes/{clienteId:int}/atendimentos")]
    [ProducesResponseType(typeof(IReadOnlyList<AtendimentoSaidaDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IReadOnlyList<AtendimentoSaidaDto>>> ListarPorCliente(int clienteId)
    {
        return Ok(await _atendimentoService.ListarPorClienteAsync(clienteId));
    }

    [HttpPut("api/atendimentos/{id:int}")]
    [ProducesResponseType(typeof(AtendimentoSaidaDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<AtendimentoSaidaDto>> Atualizar(int id, [FromBody] AtendimentoAtualizarDto dto)
    {
        return Ok(await _atendimentoService.AtualizarAsync(id, dto));
    }

    [HttpDelete("api/atendimentos/{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Excluir(int id)
    {
        await _atendimentoService.ExcluirAsync(id);
        return NoContent();
    }
}
