// HelpSphere.Domain/Entities/User.cs
using HelpSphere.Domain.Common;
using HelpSphere.Domain.Enums;

namespace HelpSphere.Domain.Entities;

public class User : BaseEntity, IAuditable, ISoftDeletable
{
    public string FullName { get; private set; } = default!;
    public string Email { get; private set; } = default!;
    public string Username { get; private set; } = default!;
    public string PasswordHash { get; private set; } = default!;
    public UserRole Role { get; private set; }
    public bool IsActive { get; private set; } = true;
    public bool MustChangePassword { get; private set; }
    public string? RefreshTokenHash { get; private set; }
    public DateTime? RefreshTokenExpiresAt { get; private set; }
    public string? AvatarUrl { get; private set; }

    public string? PasswordResetTokenHash { get; private set; }
    public DateTime? PasswordResetTokenExpiresAt { get; private set; }

    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public bool IsDeleted { get; private set; }
    public DateTime? DeletedAt { get; private set; }

    private User() { } // EF Core

    public User(string fullName, string email, string username, string passwordHash,
        UserRole role, bool mustChangePassword = false)
    {
        FullName = Guard.NotEmpty(fullName, nameof(fullName));
        Email = Guard.NotEmpty(email, nameof(email));
        Username = Guard.NotEmpty(username, nameof(username));
        PasswordHash = Guard.NotEmpty(passwordHash, nameof(passwordHash));
        Role = role;
        MustChangePassword = mustChangePassword;
    }

    public void SetRefreshToken(string tokenHash, DateTime expiresAt)
    {
        RefreshTokenHash = tokenHash;
        RefreshTokenExpiresAt = expiresAt;
    }

    public void ClearRefreshToken()
    {
        RefreshTokenHash = null;
        RefreshTokenExpiresAt = null;
    }

    public void ChangePassword(string newHash, bool clearMustChangeFlag = true)
    {
        PasswordHash = Guard.NotEmpty(newHash, nameof(newHash));
        if (clearMustChangeFlag) MustChangePassword = false;
    }

    public void SetAvatarUrl(string url) => AvatarUrl = url;

    public void SetPasswordResetToken(string tokenHash, DateTime expiresAt)
    {
        PasswordResetTokenHash = tokenHash;
        PasswordResetTokenExpiresAt = expiresAt;
    }

    public void ClearPasswordResetToken()
    {
        PasswordResetTokenHash = null;
        PasswordResetTokenExpiresAt = null;
    }
    public void AdminResetPassword(string newHash)
    {
        PasswordHash = Guard.NotEmpty(newHash, nameof(newHash));
        MustChangePassword = true; // force them to set a new one at next login
    }
    public void Deactivate() => IsActive = false;
    public void Activate() => IsActive = true;

    public void SoftDelete()
    {
        if (IsDeleted) return;
        IsDeleted = true;
        DeletedAt = DateTime.UtcNow;
    }
}