using ITFlow.Application.Interfaces.Repositories;
using ITFlow.Domain.Entities;
using ITFlow.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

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

    public async Task<IReadOnlyList<HistoricoChamado>> ListarPorChamadoIdAsync(
    Guid chamadoId)
    {
        return await _context.HistoricosChamado
            .AsNoTracking()
            .Where(historico => historico.ChamadoId == chamadoId)
            .OrderBy(historico => historico.DataHora)
            .ToListAsync();
    }
}
