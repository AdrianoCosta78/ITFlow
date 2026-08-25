using ITFlow.Application.Interfaces.Repositories;
using ITFlow.Domain.Entities;
using ITFlow.Domain.Enums;

namespace ITFlow.Application.Features.Chamados.Commands.ResolverChamado;

public class ResolverChamadoCommandHandler
{
    private readonly IChamadoRepository _chamadoRepository;
    private readonly IHistoricoChamadoRepository _historicoRepository;

    public ResolverChamadoCommandHandler(
        IChamadoRepository chamadoRepository,
        IHistoricoChamadoRepository historicoRepository)
    {
        _chamadoRepository = chamadoRepository;
        _historicoRepository = historicoRepository;
    }

    public async Task HandleAsync(ResolverChamadoCommand command)
    {
        var chamado =
            await _chamadoRepository.ObterPorIdAsync(command.ChamadoId);

        if (chamado is null)
        {
            throw new InvalidOperationException(
                "Chamado não encontrado.");
        }

        chamado.Resolver(command.Solucao);

        await _chamadoRepository.AtualizarAsync(chamado);

        var historico = new HistoricoChamado(
            chamado.Id,
            TipoAcaoChamado.Resolucao,
            $"Chamado resolvido. Solução: {command.Solucao}",
            command.TecnicoId);

        await _historicoRepository.AdicionarAsync(historico);
    }
}
