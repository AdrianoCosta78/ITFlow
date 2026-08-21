using System;
using System.Collections.Generic;
using System.Text;
using ITFlow.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ITFlow.Infrastructure.Persistence;

public class ITFlowDbContext : DbContext
{
    public ITFlowDbContext(
        DbContextOptions<ITFlowDbContext> options)
        : base(options)
    {
    }

    public DbSet<Chamado> Chamados => Set<Chamado>();

    public DbSet<HistoricoChamado> HistoricosChamado =>
        Set<HistoricoChamado>();
}