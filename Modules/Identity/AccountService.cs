using System.Text;
using api_rest.Infrastructure.Api;
using api_rest.Modules.Authorization.Domain;
using api_rest.Modules.Identity.Domain;
using api_rest.Testalume.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;

namespace api_rest.Modules.Identity;

/// <summary>Cadastro, confirmação de e-mail e redefinição de senha.</summary>
public sealed class AccountService(
    UserManager<AppUser> users,
    TestalumeDbContext context,
    IAccountEmailSender emails,
    TimeProvider time)
{
    private const string InvalidToken = "The token is invalid or expired.";

    public async Task RegisterAsync(string email, CancellationToken cancellationToken)
    {
        var user = await users.FindByEmailAsync(email);
        if (user is null)
        {
            user = new AppUser { Id = Guid.NewGuid(), UserName = email, Email = email, CreatedAt = time.GetUtcNow() };
            if (!(await users.CreateAsync(user)).Succeeded)
            {
                return;
            }
        }

        // A resposta é a mesma para qualquer situação da conta.
        if (!user.EmailConfirmed)
        {
            var token = await users.GenerateEmailConfirmationTokenAsync(user);
            await emails.SendEmailConfirmationAsync(user.Email!, Pack(user.Id, token), cancellationToken);
        }
    }

    public async Task ConfirmEmailAsync(EmailConfirmationRequest request, CancellationToken cancellationToken)
    {
        var (user, token) = await UnpackAsync(request.Token);
        if (user.EmailConfirmed)
        {
            throw ApiException.Invalid(InvalidToken);
        }

        await using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);
        if (!(await users.ConfirmEmailAsync(user, token)).Succeeded)
        {
            throw ApiException.Invalid(InvalidToken);
        }

        EnsureSucceeded(await users.AddPasswordAsync(user, request.Password));
        context.ScopedRoleAssignments.Add(new ScopedRoleAssignment
        {
            UserId = user.Id,
            Role = Roles.Member,
            GrantedAt = time.GetUtcNow(),
            Justification = "E-mail verified."
        });
        await context.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
    }

    public async Task RequestPasswordResetAsync(string email, CancellationToken cancellationToken)
    {
        var user = await users.FindByEmailAsync(email);
        if (user is { EmailConfirmed: true })
        {
            var token = await users.GeneratePasswordResetTokenAsync(user);
            await emails.SendPasswordResetAsync(user.Email!, Pack(user.Id, token), cancellationToken);
        }
    }

    public async Task ResetPasswordAsync(PasswordResetRequest request, CancellationToken cancellationToken)
    {
        var (user, token) = await UnpackAsync(request.Token);
        var result = await users.ResetPasswordAsync(user, token, request.NewPassword);
        if (!result.Succeeded)
        {
            throw ApiException.Invalid(InvalidToken);
        }

        await users.SetLockoutEndDateAsync(user, null);
        await users.ResetAccessFailedCountAsync(user);
        await context.AuthSessions
            .Where(session => session.UserId == user.Id && session.RevokedAt == null)
            .ExecuteUpdateAsync(set => set.SetProperty(s => s.RevokedAt, time.GetUtcNow()), cancellationToken);
    }

    private static void EnsureSucceeded(IdentityResult result)
    {
        if (!result.Succeeded)
        {
            throw ApiException.Invalid(string.Join(' ', result.Errors.Select(error => error.Description)));
        }
    }

    private static string Pack(Guid userId, string token) =>
        WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes($"{userId:N}:{token}"));

    private async Task<(AppUser User, string Token)> UnpackAsync(string packed)
    {
        try
        {
            var parts = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(packed)).Split(':', 2);
            if (parts.Length == 2
                && Guid.TryParseExact(parts[0], "N", out var userId)
                && await users.FindByIdAsync(userId.ToString()) is { } user)
            {
                return (user, parts[1]);
            }
        }
        catch (FormatException)
        {
            // Token malformado recebe a mesma resposta de token expirado.
        }

        throw ApiException.Invalid(InvalidToken);
    }
}
