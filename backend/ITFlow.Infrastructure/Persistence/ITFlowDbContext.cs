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

    public DbSet<Chamado> Chamados =>
        Set<Chamado>();

    public DbSet<HistoricoChamado> HistoricosChamado =>
        Set<HistoricoChamado>();

    public DbSet<Usuario> Usuarios =>
        Set<Usuario>();

    public DbSet<Equipe> Equipes =>
        Set<Equipe>();

    public DbSet<Categoria> Categorias =>
        Set<Categoria>();

    public DbSet<RegraSla> RegrasSla =>
        Set<RegraSla>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(ITFlowDbContext).Assembly);

        base.OnModelCreating(modelBuilder);
    }
}