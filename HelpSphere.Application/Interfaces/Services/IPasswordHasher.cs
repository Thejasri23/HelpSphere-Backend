// HelpSphere.Application/Interfaces/Services/IPasswordHasher.cs
namespace HelpSphere.Application.Interfaces.Services;

public interface IPasswordHasher
{
    string Hash(string plainPassword);
    bool Verify(string plainPassword, string hash);
}