using System;
using System.Collections.Generic;
using System.Text;
using ITFlow.Application.Interfaces.Repositories;
using ITFlow.Domain.Entities;
using ITFlow.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;


namespace ITFlow.Infrastructure.Repositories;

public class ChamadoRepository : IChamadoRepository
{
    private readonly ITFlowDbContext _context;

    public ChamadoRepository(ITFlowDbContext context)
    {
        _context = context;
    }

    public async Task AdicionarAsync(Chamado chamado)
    {
        await _context.Chamados.AddAsync(chamado);

        await _context.SaveChangesAsync();
    }

    public async Task<Chamado?> ObterPorIdAsync(Guid id)
    {
        return await _context.Chamados
            .FirstOrDefaultAsync(chamado => chamado.Id == id);
    }
    public async Task<IReadOnlyList<Chamado>> ListarAsync()
    {
        return await _context.Chamados
            .AsNoTracking()
            .ToListAsync();
    }
    public async Task AtualizarAsync(Chamado chamado)
    {
        _context.Chamados.Update(chamado);
        await _context.SaveChangesAsync();
    }

}
