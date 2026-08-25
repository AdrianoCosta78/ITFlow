using ITFlow.Application.Features.Chamados.Commands.RetornarAtendimento;
using ITFlow.Application.Interfaces.Repositories;
using ITFlow.Domain.Entities;
using ITFlow.Domain.Enums;

namespace ITFlow.Application.Features.Chamados.Commands.RetomarAtendimento;

public class RetomarAtendimentoCommandHandler
{
    private readonly IChamadoRepository _chamadoRepository;
    private readonly IHistoricoChamadoRepository _historicoRepository;

    public RetomarAtendimentoCommandHandler(
        IChamadoRepository chamadoRepository,
        IHistoricoChamadoRepository historicoRepository)
    {
        _chamadoRepository = chamadoRepository;
        _historicoRepository = historicoRepository;
    }

    public async Task HandleAsync(RetomarAtendimentoCommand command)
    {
        var chamado =
            await _chamadoRepository.ObterPorIdAsync(command.ChamadoId);

        if (chamado is null)
        {
            throw new InvalidOperationException(
                "Chamado não encontrado.");
        }

        chamado.RetomarAtendimento();

        await _chamadoRepository.AtualizarAsync(chamado);

        var historico = new HistoricoChamado(
            chamado.Id,
            TipoAcaoChamado.RetomadaAtendimento,
            "Atendimento retomado.",
            command.TecnicoId);

        await _historicoRepository.AdicionarAsync(historico);
    }
}
