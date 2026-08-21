using System;
using System.Collections.Generic;
using System.Text;
using ITFlow.Application.Interfaces.Repositories;
using ITFlow.Domain.Entities;
using ITFlow.Infrastructure.Persistence;

namespace ITFlow.Infrastructure.Repositories;

public class HistoricoChamadoRepository
    : IHistoricoChamadoRepository
{
    private readonly ITFlowDbContext _context;

    public HistoricoChamadoRepository(
        ITFlowDbContext context)
    {
        _context = context;
    }

    public async Task AdicionarAsync(
        HistoricoChamado historico)
    {
        await _context.HistoricosChamado.AddAsync(historico);

        await _context.SaveChangesAsync();
    }
}
