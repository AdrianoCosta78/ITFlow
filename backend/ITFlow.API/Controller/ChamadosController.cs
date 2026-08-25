using ITFlow.Application.Features.Chamados.Commands.AbrirChamado;
using ITFlow.Application.Features.Chamados.Queries.ObterChamadoPorId;
using Microsoft.AspNetCore.Mvc;

namespace ITFlow.API.Controller;

[ApiController]
[Route("api/[controller]")]
public class ChamadosController : ControllerBase
{
    private readonly AbrirChamadoCommandHandler _abrirChamadoCommandHandler;
    private readonly ObterChamadoPorIdQueryHandler _obterChamadoPorIdQueryHandler;
    public ChamadosController(AbrirChamadoCommandHandler abrirChamadoCommandHandler,
        ObterChamadoPorIdQueryHandler obterChamadoPorIdQueryHandler)
    {
        _abrirChamadoCommandHandler = abrirChamadoCommandHandler;
        _obterChamadoPorIdQueryHandler = obterChamadoPorIdQueryHandler;
    }
    [HttpPost]
    public async Task<IActionResult> AbrirChamado([FromBody] AbrirChamadoCommand command)
    {
        var chamado = await _abrirChamadoCommandHandler.HandleAsync(command);
        
        return Ok(chamado);
    }
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> ObterChamadoPorId(Guid id)
    {
        var query = new ObterChamadoPorIdQuery { Id = id };
       
        var chamado = await _obterChamadoPorIdQueryHandler.HandleAsync(query);
        
        if (chamado == null)
        {
            return NotFound();
        }

        return Ok(chamado);
    }
}