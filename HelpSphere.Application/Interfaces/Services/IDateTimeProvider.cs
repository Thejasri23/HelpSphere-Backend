// HelpSphere.Application/Interfaces/Services/IDateTimeProvider.cs
namespace HelpSphere.Application.Interfaces.Services;

public interface IDateTimeProvider
{
    DateTime UtcNow { get; }
}