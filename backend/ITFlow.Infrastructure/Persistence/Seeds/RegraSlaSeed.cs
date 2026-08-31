using ITFlow.Domain.Entities;
using ITFlow.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace ITFlow.Infrastructure.Persistence.Seeds;

public static class RegraSlaSeed
{
    public static async Task SeedAsync(ITFlowDbContext context)
    {
        var regras = new[]
        {
            new RegraSla(
                Prioridade.Baixa,
                240,
                2880),

            new RegraSla(
                Prioridade.Media,
                120,
                1440),

            new RegraSla(
                Prioridade.Alta,
                60,
                480),

            new RegraSla(
                Prioridade.Critica,
                30,
                240)
        };

        foreach (var regra in regras)
        {
            var existe = await context.RegrasSla
                .AnyAsync(r =>
                    r.Prioridade == regra.Prioridade &&
                    r.EquipeId == null);

            if (!existe)
            {
                await context.RegrasSla.AddAsync(regra);
            }
        }

        await context.SaveChangesAsync();
    }
}
