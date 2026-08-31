namespace ITFlow.Application.Interfaces.Services;

public interface IPasswordHasherService
{
    string Hash(string senha);

    bool Verify(
        string senha,
        string senhaHash);
}
