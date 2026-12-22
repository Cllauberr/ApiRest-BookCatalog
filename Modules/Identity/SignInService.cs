using api_rest.Infrastructure.Api;
using api_rest.Modules.Authorization.Domain;
using api_rest.Modules.Identity.Domain;
using api_rest.Testalume.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace api_rest.Modules.Identity;

/// <summary>Login, segundo fator e cadastro de TOTP.</summary>
public sealed class SignInService(
    UserManager<AppUser> users,
    TestalumeDbContext context,
    TokenService tokens,
    IPasswordHasher<AppUser> hasher,
    TimeProvider time)
{
    private static readonly TimeSpan ChallengeLifetime = TimeSpan.FromMinutes(5);
    private static readonly TimeSpan RecentAuthentication = TimeSpan.FromMinutes(10);
    private static readonly string DummyHash = new PasswordHasher<AppUser>().HashPassword(new AppUser(), Guid.NewGuid().ToString());

    public async Task<object> SignInAsync(CredentialsRequest request, CancellationToken cancellationToken)
    {
        var user = await users.FindByEmailAsync(request.Email);
        if (user is not { EmailConfirmed: true, PasswordHash: not null } || await users.IsLockedOutAsync(user))
        {
            // Mantém o custo parecido quando a conta não pode autenticar.
            hasher.VerifyHashedPassword(new AppUser(), DummyHash, request.Password);
            throw ApiException.Unauthorized();
        }

        if (!await users.CheckPasswordAsync(user, request.Password))
        {
            await users.AccessFailedAsync(user);
            throw ApiException.Unauthorized();
        }

        if (await users.GetTwoFactorEnabledAsync(user))
        {
            // O contador de falhas só zera após o segundo fator.
            var token = OpaqueToken.Create();
            var expiresAt = time.GetUtcNow() + ChallengeLifetime;
            context.MfaChallenges.Add(new MfaChallenge { UserId = user.Id, TokenHash = OpaqueToken.Hash(token), ExpiresAt = expiresAt });
            await context.SaveChangesAsync(cancellationToken);
            return new MfaChallengeResponse("mfaRequired", token, expiresAt);
        }

        await users.ResetAccessFailedCountAsync(user);
        var isAdmin = await context.ScopedRoleAssignments.AnyAsync(
            a => a.UserId == user.Id && a.RevokedAt == null && Roles.Administrative.Contains(a.Role), cancellationToken);
        return await tokens.CreateSessionAsync(user, false, isAdmin, cancellationToken);
    }

    public async Task<SessionTokensResponse> CompleteMfaAsync(MfaLoginRequest request, CancellationToken cancellationToken)
    {
        var hash = OpaqueToken.Hash(request.ChallengeToken);
        var challenge = await context.MfaChallenges.AsNoTracking()
            .SingleOrDefaultAsync(c => c.TokenHash == hash, cancellationToken)
            ?? throw ApiException.Unauthorized();
        var now = time.GetUtcNow();
        var consumed = await context.MfaChallenges
            .Where(c => c.Id == challenge.Id && c.ConsumedAt == null && c.ExpiresAt > now)
            .ExecuteUpdateAsync(set => set.SetProperty(c => c.ConsumedAt, now), cancellationToken);
        var user = await users.FindByIdAsync(challenge.UserId.ToString());
        if (consumed == 0 || user is null || await users.IsLockedOutAsync(user))
        {
            throw ApiException.Unauthorized();
        }

        var valid = request.Method == "totp"
            ? await VerifyTotpAsync(user, request.Code)
            : (await users.RedeemTwoFactorRecoveryCodeAsync(user, request.Code)).Succeeded;
        if (!valid)
        {
            await users.AccessFailedAsync(user);
            throw ApiException.Unauthorized();
        }

        await users.ResetAccessFailedCountAsync(user);
        return await tokens.CreateSessionAsync(user, true, false, cancellationToken);
    }

    public async Task<TotpEnrollmentResponse> StartTotpAsync(Guid userId, Guid sessionId, CancellationToken cancellationToken)
    {
        var (user, session) = await RequireRecentSessionAsync(userId, sessionId, cancellationToken);
        if (user.TwoFactorEnabled)
        {
            throw ApiException.Conflict("TOTP is already enabled.");
        }

        await users.ResetAuthenticatorKeyAsync(user);
        await KeepSessionAsync(user, session, cancellationToken);

        var key = (await users.GetAuthenticatorKeyAsync(user))!;
        var uri = $"otpauth://totp/TESTALUME:{Uri.EscapeDataString(user.Email!)}?secret={key}&issuer=TESTALUME&digits=6";
        return new TotpEnrollmentResponse(key, uri);
    }

    public async Task<RecoveryCodesResponse> ConfirmTotpAsync(
        Guid userId, Guid sessionId, string code, CancellationToken cancellationToken)
    {
        var (user, session) = await RequireRecentSessionAsync(userId, sessionId, cancellationToken);
        if (user.TwoFactorEnabled)
        {
            throw ApiException.Conflict("TOTP is already enabled.");
        }

        if (!await VerifyTotpAsync(user, code))
        {
            throw ApiException.Invalid("The code is invalid.");
        }

        await users.SetTwoFactorEnabledAsync(user, true);
        var codes = await users.GenerateNewTwoFactorRecoveryCodesAsync(user, 10);
        session.MfaSatisfied = true;
        await KeepSessionAsync(user, session, cancellationToken);
        return new RecoveryCodesResponse(codes!.ToList());
    }

    private async Task<bool> VerifyTotpAsync(AppUser user, string code)
    {
        var hash = OpaqueToken.Hash(code);
        var now = time.GetUtcNow();
        if (user.LastTotpHash == hash && now - user.LastTotpAt < TimeSpan.FromMinutes(5))
        {
            return false;
        }

        if (!await users.VerifyTwoFactorTokenAsync(user, TokenOptions.DefaultAuthenticatorProvider, code))
        {
            return false;
        }

        user.LastTotpHash = hash;
        user.LastTotpAt = now;
        return (await users.UpdateAsync(user)).Succeeded;
    }

    private async Task<(AppUser, AuthSession)> RequireRecentSessionAsync(
        Guid userId, Guid sessionId, CancellationToken cancellationToken)
    {
        var session = await context.AuthSessions.SingleAsync(s => s.Id == sessionId, cancellationToken);
        if (time.GetUtcNow() - session.CreatedAt > RecentAuthentication)
        {
            throw ApiException.Unauthorized("Sign in again to change the second factor.", "reauthentication_required");
        }

        var user = await users.FindByIdAsync(userId.ToString()) ?? throw ApiException.Unauthorized();
        return (user, session);
    }

    // Alterar o segundo fator troca o security stamp e encerra as demais sessões.
    private async Task KeepSessionAsync(AppUser user, AuthSession session, CancellationToken cancellationToken)
    {
        session.SecurityStamp = user.SecurityStamp!;
        await context.SaveChangesAsync(cancellationToken);
    }
}
