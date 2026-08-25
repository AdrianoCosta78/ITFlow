using ITFlow.Application.Interfaces.Repositories;
using ITFlow.Domain.Entities;

namespace ITFlow.Application.Features.Chamados.Queries.ListarChamados;

public class ListarChamadosQueryHandler
{
    private readonly IChamadoRepository _chamadoRepository;
    public ListarChamadosQueryHandler(IChamadoRepository chamadoRepository)
    {
        _chamadoRepository = chamadoRepository;
    }
    public async Task<IReadOnlyList<Chamado>> HandleAsync(ListarChamadosQuery query)
    {
        return await _chamadoRepository.ListarAsync();
    }
}
