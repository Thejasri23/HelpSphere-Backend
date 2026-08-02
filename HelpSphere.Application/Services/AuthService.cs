// HelpSphere.Application/Services/AuthService.cs
using HelpSphere.Application.Common.Exceptions;
using HelpSphere.Application.Common.Settings;
using HelpSphere.Application.DTOs.Auth;
using HelpSphere.Application.Interfaces.Persistence;
using HelpSphere.Application.Interfaces.Services;
using HelpSphere.Domain.Entities;
using HelpSphere.Domain.Enums;
using Microsoft.Extensions.Options;

namespace HelpSphere.Application.Services;

public class AuthService(
    IUserRepository userRepository,
    IClientProfileRepository clientProfileRepository,
    IAgentProfileRepository agentProfileRepository,
    IAgentIdGenerator agentIdGenerator,
    IPasswordHasher passwordHasher,
    ITokenService tokenService,
    IDateTimeProvider dateTimeProvider,
    IEmailService emailService,
    IOptions<AppUrlSettings> appUrlOptions)
{
    private const int RefreshTokenLifetimeDays = 7;
    private const int AccessTokenLifetimeMinutes = 15;
    private const int PasswordResetTokenLifetimeMinutes = 30;

    private readonly AppUrlSettings _appUrls = appUrlOptions.Value;
    public async Task<CreatedUserDto> CreateClientAsync(CreateClientRequest request, CancellationToken ct = default)
    {
        await EnsureUsernameAndEmailAreFreeAsync(request.Username, request.Email, ct);

        var hash = passwordHasher.Hash(request.TemporaryPassword);
        var user = new User(request.FullName, request.Email, request.Username, hash,
            UserRole.Customer, mustChangePassword: true);

        await userRepository.AddAsync(user, ct);
        await userRepository.SaveChangesAsync(ct);

        var profile = new ClientProfile(user.Id, request.CompanyName);
        await clientProfileRepository.AddAsync(profile, ct);
        await clientProfileRepository.SaveChangesAsync(ct);

        return new CreatedUserDto(user.Id, user.FullName, user.Username, user.Role.ToString(), AgentId: null);
    }

    public async Task<CreatedUserDto> CreateAgentAsync(
    CreateAgentRequest request,
    CancellationToken ct = default)
    {
        await EnsureUsernameAndEmailAreFreeAsync(
            request.Username,
            request.Email,
            ct);

        var hash = passwordHasher.Hash(request.TemporaryPassword);

        var user = new User(
            request.FullName,
            request.Email,
            request.Username,
            hash,
            UserRole.Staff,
            mustChangePassword: true);

        await userRepository.AddAsync(user, ct);
        await userRepository.SaveChangesAsync(ct);

        var agentId = await agentIdGenerator.GenerateNextAsync(ct);

        var profile = new AgentProfile(user.Id, agentId, request.Department, request.JoinedDate ?? DateTime.UtcNow.Date);

        await agentProfileRepository.AddAsync(profile, ct);
        await agentProfileRepository.SaveChangesAsync(ct);

        return new CreatedUserDto(
            user.Id,
            user.FullName,
            user.Username,
            user.Role.ToString(),
            agentId);
    }

    public async Task<AuthResultDto> LoginAsync(LoginRequest request, CancellationToken ct = default)
    {
        var user = await userRepository.GetByUsernameAsync(request.Username, ct)
            ?? throw new ForbiddenException("Invalid username or password.");

        if (!user.IsActive)
            throw new ForbiddenException("This account has been deactivated.");

        if (!passwordHasher.Verify(request.Password, user.PasswordHash))
            throw new ForbiddenException("Invalid username or password.");

        return await IssueTokensAsync(user, ct);
    }

    public async Task<AuthResultDto> RefreshAsync(string refreshToken, int userId, CancellationToken ct = default)
    {
        var user = await userRepository.GetByIdAsync(userId, ct)
            ?? throw new NotFoundException(nameof(User), userId);

        var hashed = tokenService.HashRefreshToken(refreshToken);
        if (user.RefreshTokenHash != hashed || user.RefreshTokenExpiresAt < dateTimeProvider.UtcNow)
            throw new ForbiddenException("Refresh token is invalid or expired.");

        return await IssueTokensAsync(user, ct);
    }

    public async Task LogoutAsync(int userId, CancellationToken ct = default)
    {
        var user = await userRepository.GetByIdAsync(userId, ct)
            ?? throw new NotFoundException(nameof(User), userId);

        user.ClearRefreshToken();
        userRepository.Update(user);
        await userRepository.SaveChangesAsync(ct);
    }

    public async Task ChangePasswordAsync(ChangePasswordRequest request, CancellationToken ct = default)
    {
        var user = await userRepository.GetByIdAsync(request.UserId, ct)
            ?? throw new NotFoundException(nameof(User), request.UserId);

        if (!passwordHasher.Verify(request.CurrentPassword, user.PasswordHash))
            throw new ForbiddenException("Current password is incorrect.");

        user.ChangePassword(passwordHasher.Hash(request.NewPassword));

        userRepository.Update(user);
        await userRepository.SaveChangesAsync(ct);

        await emailService.SendTemplateAsync(user.Email, "PasswordChanged",
            new { user.FullName, ChangedAt = dateTimeProvider.UtcNow.ToString("f") }, ct);
    }

    // Always succeeds from the caller's perspective — never reveals whether the email exists.
    public async Task ForgotPasswordAsync(ForgotPasswordRequest request, CancellationToken ct = default)
    {
        var user = await userRepository.GetByEmailAsync(request.Email, ct);
        if (user is null || !user.IsActive) return; // never reveal whether the email exists

        var rawToken = tokenService.GenerateRefreshToken();
        var tokenHash = tokenService.HashRefreshToken(rawToken);
        var expiresAt = DateTime.UtcNow.AddMinutes(30);

        user.SetPasswordResetToken(tokenHash, expiresAt);
        userRepository.Update(user);
        await userRepository.SaveChangesAsync(ct);

        var resetLink = $"{_appUrls.FrontendBaseUrl.TrimEnd('/')}/reset-password" +
    $"?email={Uri.EscapeDataString(user.Email)}&token={Uri.EscapeDataString(rawToken)}";

        await emailService.SendTemplateAsync(user.Email, "PasswordReset",
            new { user.FullName, ResetLink = resetLink, ExpiresInMinutes = 30 }, ct);
    }

    public async Task ResetPasswordAsync(ResetPasswordRequest request, CancellationToken ct = default)
    {
        var user = await userRepository.GetByEmailAsync(request.Email, ct)
            ?? throw new ForbiddenException("This reset link is invalid or has expired.");

        var tokenHash = tokenService.HashRefreshToken(request.Token);

        if (user.PasswordResetTokenHash != tokenHash
            || user.PasswordResetTokenExpiresAt is null
            || user.PasswordResetTokenExpiresAt < DateTime.UtcNow)
        {
            throw new ForbiddenException("This reset link is invalid or has expired.");
        }

        user.ChangePassword(passwordHasher.Hash(request.NewPassword));
        user.ClearPasswordResetToken();

        userRepository.Update(user);
        await userRepository.SaveChangesAsync(ct);

        await emailService.SendTemplateAsync(user.Email, "PasswordChanged",
            new { user.FullName, ChangedAt = DateTime.UtcNow.ToString("f") }, ct);
    }

    private async Task EnsureUsernameAndEmailAreFreeAsync(string username, string email, CancellationToken ct)
    {
        var exists = await userRepository.ExistsByUsernameOrEmailAsync(username, email, ct);
        if (exists)
            throw new ValidationException(new Dictionary<string, string[]>
            {
                ["username"] = ["Username or email is already taken."]
            });
    }

    private async Task<AuthResultDto> IssueTokensAsync(User user, CancellationToken ct)
    {
        var accessToken = tokenService.GenerateAccessToken(user);
        var refreshToken = tokenService.GenerateRefreshToken();
        var refreshHash = tokenService.HashRefreshToken(refreshToken);
        var expiresAt = dateTimeProvider.UtcNow.AddDays(RefreshTokenLifetimeDays);

        user.SetRefreshToken(refreshHash, expiresAt);
        userRepository.Update(user);
        await userRepository.SaveChangesAsync(ct);

        return new AuthResultDto(
            user.Id, user.FullName, user.Email, user.Role.ToString(),
            accessToken, refreshToken,
            dateTimeProvider.UtcNow.AddMinutes(AccessTokenLifetimeMinutes),
            user.MustChangePassword);
    }
}