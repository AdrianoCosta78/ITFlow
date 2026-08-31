using ITFlow.Application.Interfaces.Services;
using ITFlow.Domain.Entities;
using ITFlow.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace ITFlow.Infrastructure.Persistence.Seeds;

public static class UsuarioSeed
{
    public static async Task SeedAsync(
        ITFlowDbContext context,
        IPasswordHasherService passwordHasher)
    {
        const string senhaTeste = "ITFlow@123";

        var suporteTecnico = await context.Equipes
            .FirstAsync(e => e.Nome == "Suporte Técnico");

        var desenvolvimento = await context.Equipes
            .FirstAsync(e => e.Nome == "Desenvolvimento");

        var usuarios = new[]
        {
            new Usuario(
                "João Usuário",
                "usuario@itflow.com",
                passwordHasher.Hash(senhaTeste),
                PerfilUsuario.Usuario),

            new Usuario(
                "Carlos Técnico",
                "tecnico@itflow.com",
                passwordHasher.Hash(senhaTeste),
                PerfilUsuario.Tecnico,
                suporteTecnico.Id),

            new Usuario(
                "Ana Administradora",
                "admin@itflow.com",
                passwordHasher.Hash(senhaTeste),
                PerfilUsuario.Administrador),

            new Usuario(
                "Master ITFlow",
                "master@itflow.com",
                passwordHasher.Hash(senhaTeste),
                PerfilUsuario.Master),

            new Usuario(
                "Desenvolvedor ITFlow",
                "dev@itflow.com",
                passwordHasher.Hash(senhaTeste),
                PerfilUsuario.Tecnico,
                desenvolvimento.Id)
        };

        foreach (var usuario in usuarios)
        {
            var existe = await context.Usuarios
                .AnyAsync(u => u.Email == usuario.Email);

            if (!existe)
            {
                await context.Usuarios.AddAsync(usuario);
            }
        }

        await context.SaveChangesAsync();
    }
}
