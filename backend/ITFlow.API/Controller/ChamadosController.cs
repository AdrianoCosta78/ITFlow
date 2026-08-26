using ITFlow.Application.Features.Chamados.Commands.AbrirChamado;
using ITFlow.Application.Features.Chamados.Commands.AguardarUsuario;
using ITFlow.Application.Features.Chamados.Commands.AssumirChamado;
using ITFlow.Application.Features.Chamados.Commands.CancelarChamado;
using ITFlow.Application.Features.Chamados.Commands.FecharChamado;
using ITFlow.Application.Features.Chamados.Commands.IniciarAtendimento;
using ITFlow.Application.Features.Chamados.Commands.ResolverChamado;
using ITFlow.Application.Features.Chamados.Commands.RetomarAtendimento;
using ITFlow.Application.Features.Chamados.Commands.RetornarAtendimento;
using ITFlow.Application.Features.Chamados.Queries.ListarChamados;
using ITFlow.Application.Features.Chamados.Queries.ListarHistoricoChamado;
using ITFlow.Application.Features.Chamados.Queries.ObterChamadoPorId;
using Microsoft.AspNetCore.Mvc;

namespace ITFlow.API.Controller;

[ApiController]
[Route("api/[controller]")]
public class ChamadosController : ControllerBase
{
    private readonly AbrirChamadoCommandHandler _abrirChamadoCommandHandler;
    private readonly ObterChamadoPorIdQueryHandler _obterChamadoPorIdQueryHandler;
    private readonly ListarChamadosQueryHandler _listarChamadosQueryHandler;
    private readonly AssumirChamadoCommandHandler _assumirChamadoCommandHandler;
    private readonly IniciarAtendimentoCommandHandler _iniciarAtendimentoCommandHandler;
    private readonly AguardarUsuarioCommandHandler _aguardarUsuarioCommandHandler;
    private readonly RetomarAtendimentoCommandHandler _retomarAtendimentoCommandHandler;
    private readonly ResolverChamadoCommandHandler _resolverChamadoCommandHandler;    
    private readonly FecharChamadoCommandHandler _fecharChamadoCommandHandler;
    private readonly CancelarChamadoCommandHandler _cancelarChamadoCommandHandler;
    private readonly ListarHistoricoChamadoQueryHandler _listarHistoricoChamadoQueryHandler;


    public ChamadosController(AbrirChamadoCommandHandler abrirChamadoCommandHandler,
        ObterChamadoPorIdQueryHandler obterChamadoPorIdQueryHandler,
        ListarChamadosQueryHandler listarChamadosQueryHandler,
        AssumirChamadoCommandHandler assumirChamadoCommandHandler, 
        IniciarAtendimentoCommandHandler iniciarAtendimentoCommandHandler,
        AguardarUsuarioCommandHandler aguardarUsuarioCommandHandler,
        RetomarAtendimentoCommandHandler retomarAtendimentoCommandHandler,
        ResolverChamadoCommandHandler resolverChamadoCommandHandler,
        FecharChamadoCommandHandler fecharChamadoCommandHandler,
        CancelarChamadoCommandHandler cancelarChamadoCommandHandler,
        ListarHistoricoChamadoQueryHandler listarHistoricoChamadoQueryHandler)
    {
        _abrirChamadoCommandHandler = abrirChamadoCommandHandler;
        _obterChamadoPorIdQueryHandler = obterChamadoPorIdQueryHandler;
        _listarChamadosQueryHandler = listarChamadosQueryHandler;
        _assumirChamadoCommandHandler = assumirChamadoCommandHandler;
        _iniciarAtendimentoCommandHandler = iniciarAtendimentoCommandHandler;
        _aguardarUsuarioCommandHandler = aguardarUsuarioCommandHandler;
        _retomarAtendimentoCommandHandler = retomarAtendimentoCommandHandler;
        _resolverChamadoCommandHandler = resolverChamadoCommandHandler;
        _fecharChamadoCommandHandler = fecharChamadoCommandHandler;
        _cancelarChamadoCommandHandler = cancelarChamadoCommandHandler;
        _listarHistoricoChamadoQueryHandler = listarHistoricoChamadoQueryHandler;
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
    [HttpGet]
    public async Task<IActionResult> ListarChamados()
    {
        var query = new ListarChamadosQuery();

        var chamados =
            await _listarChamadosQueryHandler.HandleAsync(query);

        return Ok(chamados);
    }
    [HttpPost("{id:guid}/assumir")]
    public async Task<IActionResult> AssumirChamado(
    Guid id,
    [FromBody] AssumirChamadoCommand command)
    {
        command.ChamadoId = id;

        await _assumirChamadoCommandHandler.HandleAsync(command);

        return NoContent();
    }
    [HttpPost("{id:guid}/iniciar-atendimento")]
    public async Task<IActionResult> IniciarAtendimento(
    Guid id,
    [FromBody] IniciarAtendimentoCommand command)
    {
        command.ChamadoId = id;

        await _iniciarAtendimentoCommandHandler
            .HandleAsync(command);

        return NoContent();
    }
    [HttpPost("{id:guid}/aguardar-usuario")]
    public async Task<IActionResult> AguardarUsuario(
    Guid id,
    [FromBody] AguardarUsuarioCommand command)
    {
        command.ChamadoId = id;

        await _aguardarUsuarioCommandHandler.HandleAsync(command);

        return NoContent();
    }
    [HttpPost("{id:guid}/retomar-atendimento")]
    public async Task<IActionResult> RetomarAtendimento(
    Guid id,
    [FromBody] RetomarAtendimentoCommand command)
    {
        command.ChamadoId = id;

        await _retomarAtendimentoCommandHandler.HandleAsync(command);

        return NoContent();
    }
    [HttpPost("{id:guid}/resolver")]
    public async Task<IActionResult> ResolverChamado(
    Guid id,
    [FromBody] ResolverChamadoCommand command)
    {
        command.ChamadoId = id;

        await _resolverChamadoCommandHandler.HandleAsync(command);

        return NoContent();
    }
    [HttpPost("{id:guid}/fechar")]
    public async Task<IActionResult> FecharChamado(
    Guid id,
    [FromBody] FecharChamadoCommand command)
    {
        command.ChamadoId = id;

        await _fecharChamadoCommandHandler.HandleAsync(command);

        return NoContent();
    }
    [HttpPost("{id:guid}/cancelar")]
    public async Task<IActionResult> CancelarChamado(
    Guid id,
    [FromBody] CancelarChamadoCommand command)
    {
        command.ChamadoId = id;

        await _cancelarChamadoCommandHandler.HandleAsync(command);

        return NoContent();
    }
    [HttpGet("{id:guid}/historico")]
    public async Task<IActionResult> ListarHistorico(Guid id)
    {
        var query = new ListarHistoricoChamadoQuery
        {
            ChamadoId = id
        };

        var historico =
            await _listarHistoricoChamadoQueryHandler.HandleAsync(query);

        return Ok(historico);
    }

}