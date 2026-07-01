// HelpSphere.Domain/Common/ISoftDeletable.cs
namespace HelpSphere.Domain.Common;

public interface ISoftDeletable
{
    bool IsDeleted { get; }
    DateTime? DeletedAt { get; }
}