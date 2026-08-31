using ITFlow.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ITFlow.Infrastructure.Persistence.Seeds;

public static class EquipeSeed
{
    public static async Task SeedAsync(ITFlowDbContext context)
    {
        

        var equipes = new[]
        {
             new Equipe(
                 "Infraestrutura",
                 "Equipe responsável por redes, servidores, infraestrutura e serviços de TI."),
         
             new Equipe(
                 "Suporte Técnico",
                 "Equipe responsável pelo atendimento e suporte técnico aos usuários."),
         
             new Equipe(
                 "Desenvolvimento",
                 "Equipe responsável por sistemas, aplicações e desenvolvimento de software.")
                 };

        foreach (var equipe in equipes)
        {
            var existe = await context.Equipes
                .AnyAsync(e => e.Nome == equipe.Nome);

            if (!existe)
            {
                await context.Equipes.AddAsync(equipe);
            }
        }

        await context.SaveChangesAsync();
    }
}
