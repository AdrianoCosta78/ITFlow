using ITFlow.Application.Features.Chamados.Commands.AbrirChamado;
using Microsoft.AspNetCore.Mvc;

namespace ITFlow.API.Controller;

[ApiController]
[Route("api/[controller]")]
public class ChamadosController :ControllerBase
{
    private readonly AbrirChamadoCommandHandler _abrirChamadoCommandHandler;
    public ChamadosController(AbrirChamadoCommandHandler abrirChamadoCommandHandler)
    {
        _abrirChamadoCommandHandler = abrirChamadoCommandHandler;
    }
    [HttpPost]
    public async Task<IActionResult> AbrirChamado([FromBody] AbrirChamadoCommand command)
    {
        var chamado = await _abrirChamadoCommandHandler.HandleAsync(command);
        
        return Ok(chamado);
    }
}