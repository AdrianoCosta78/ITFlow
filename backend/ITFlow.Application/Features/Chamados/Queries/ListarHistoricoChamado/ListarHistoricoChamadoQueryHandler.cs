using ITFlow.Application.Interfaces.Repositories;
using ITFlow.Domain.Entities;

namespace ITFlow.Application.Features.Chamados.Queries.ListarHistoricoChamado;

public class ListarHistoricoChamadoQueryHandler
{
    private readonly IHistoricoChamadoRepository _historicoRepository;

    public ListarHistoricoChamadoQueryHandler(
        IHistoricoChamadoRepository historicoRepository)
    {
        _historicoRepository = historicoRepository;
    }

    public async Task<IReadOnlyList<HistoricoChamado>> HandleAsync(
        ListarHistoricoChamadoQuery query)
    {
        return await _historicoRepository
            .ListarPorChamadoIdAsync(query.ChamadoId);
    }
}
