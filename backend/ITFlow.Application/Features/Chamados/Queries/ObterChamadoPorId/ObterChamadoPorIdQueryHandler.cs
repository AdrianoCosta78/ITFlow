using ITFlow.Application.Features.Chamados.Queries.ObterChamadoPorId;
using ITFlow.Application.Interfaces.Repositories;
using ITFlow.Domain.Entities;

namespace ITFlow.Application.Features.Chamados.Queries.ObterChamadoPorId;

public class ObterChamadoPorIdQueryHandler
{
    private readonly IChamadoRepository _chamadoRepository;

    public ObterChamadoPorIdQueryHandler(
        IChamadoRepository chamadoRepository)
    {
        _chamadoRepository = chamadoRepository;
    }

    public async Task<Chamado?> HandleAsync(
        ObterChamadoPorIdQuery query)
    {
        return await _chamadoRepository.ObterPorIdAsync(query.Id);
    }
}
