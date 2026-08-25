using ITFlow.Application.Interfaces.Repositories;
using ITFlow.Domain.Entities;
using ITFlow.Domain.Enums;

namespace ITFlow.Application.Features.Chamados.Commands.CancelarChamado;

public class CancelarChamadoCommandHandler
{
    private readonly IChamadoRepository _chamadoRepository;
    private readonly IHistoricoChamadoRepository _historicoRepository;

    public CancelarChamadoCommandHandler(
        IChamadoRepository chamadoRepository,
        IHistoricoChamadoRepository historicoRepository)
    {
        _chamadoRepository = chamadoRepository;
        _historicoRepository = historicoRepository;
    }

    public async Task HandleAsync(CancelarChamadoCommand command)
    {
        var chamado =
            await _chamadoRepository.ObterPorIdAsync(command.ChamadoId);

        if (chamado is null)
        {
            throw new InvalidOperationException(
                "Chamado não encontrado.");
        }

        chamado.Cancelar(command.Motivo);

        await _chamadoRepository.AtualizarAsync(chamado);

        var historico = new HistoricoChamado(
            chamado.Id,
            TipoAcaoChamado.Cancelamento,
            $"Chamado cancelado. Motivo: {command.Motivo}",
            command.UsuarioId);

        await _historicoRepository.AdicionarAsync(historico);
    }
}
