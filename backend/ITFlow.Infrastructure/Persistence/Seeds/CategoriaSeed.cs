using ITFlow.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ITFlow.Infrastructure.Persistence.Seeds;

public static class CategoriaSeed
{
    public static async Task SeedAsync(ITFlowDbContext context)
    {
       

        var suporteTecnico = await context.Equipes
            .FirstAsync(e => e.Nome == "Suporte Técnico");

        var infraestrutura = await context.Equipes
            .FirstAsync(e => e.Nome == "Infraestrutura");

        var desenvolvimento = await context.Equipes
            .FirstAsync(e => e.Nome == "Desenvolvimento");

        var categorias = new[]
        {
            new Categoria(
                "Hardware",
                "Problemas relacionados a computadores, periféricos e equipamentos.",
                suporteTecnico.Id),

            new Categoria(
                "Software",
                "Instalação, configuração ou problemas com softwares.",
                suporteTecnico.Id),

            new Categoria(
                "Impressora",
                "Problemas relacionados a impressoras e impressão.",
                suporteTecnico.Id),

            new Categoria(
                "Acesso e Usuário",
                "Problemas relacionados a contas, acessos e permissões.",
                suporteTecnico.Id),

            new Categoria(
                "Rede",
                "Problemas relacionados à conectividade e infraestrutura de rede.",
                infraestrutura.Id),

            new Categoria(
                "Servidor",
                "Problemas relacionados a servidores e serviços de infraestrutura.",
                infraestrutura.Id),

            new Categoria(
                "Backup",
                "Solicitações e problemas relacionados a backups.",
                infraestrutura.Id),

            new Categoria(
                "Erro em Sistema",
                "Falhas ou comportamentos inesperados em sistemas.",
                desenvolvimento.Id),

            new Categoria(
                "Solicitação de Melhoria",
                "Solicitações de melhoria em funcionalidades existentes.",
                desenvolvimento.Id),

            new Categoria(
                "Nova Funcionalidade",
                "Solicitações para criação de novas funcionalidades.",
                desenvolvimento.Id)
        };

        foreach (var categoria in categorias)
        {
            var existe = await context.Categorias
                .AnyAsync(c => c.Nome == categoria.Nome);

            if (!existe)
            {
                await context.Categorias.AddAsync(categoria);
            }
        }

        await context.SaveChangesAsync();
    }
}
