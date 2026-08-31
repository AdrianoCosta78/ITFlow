using ITFlow.Application.Interfaces.Services;
using Microsoft.AspNetCore.Identity;

namespace ITFlow.Infrastructure.Services;

public class PasswordHasherService : IPasswordHasherService
{
    private readonly PasswordHasher<object> _passwordHasher = new();

    public string Hash(string senha)
    {
        return _passwordHasher.HashPassword(
            null!,
            senha);
    }

    public bool Verify(
        string senha,
        string senhaHash)
    {
        var resultado = _passwordHasher.VerifyHashedPassword(
            null!,
            senhaHash,
            senha);

        return resultado != PasswordVerificationResult.Failed;
    }
}
