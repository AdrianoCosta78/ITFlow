using ITFlow.Application.Interfaces.Repositories;
using ITFlow.Domain.Entities;
using ITFlow.Domain.Enums;

namespace ITFlow.Application.Features.Chamados.Commands.IniciarAtendimento;

public class IniciarAtendimentoCommandHandler
{
    private readonly IChamadoRepository _chamadoRepository;
    private readonly IHistoricoChamadoRepository _historicoRepository;

    public IniciarAtendimentoCommandHandler(
        IChamadoRepository chamadoRepository,
        IHistoricoChamadoRepository historicoRepository)
    {
        _chamadoRepository = chamadoRepository;
        _historicoRepository = historicoRepository;
    }

    public async Task HandleAsync(
        IniciarAtendimentoCommand command)
    {
        var chamado =
            await _chamadoRepository.ObterPorIdAsync(command.ChamadoId);

        if (chamado is null)
        {
            throw new InvalidOperationException(
                "Chamado não encontrado.");
        }

        chamado.IniciarAtendimento();

        await _chamadoRepository.AtualizarAsync(chamado);

        var historico = new HistoricoChamado(
            chamado.Id,
            TipoAcaoChamado.InicioAtendimento,
            "Atendimento iniciado.",
            command.TecnicoId);

        await _historicoRepository.AdicionarAsync(historico);
    }
}
