using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using api_rest.Infrastructure.Api;
using api_rest.Modules.Identity.Domain;
using api_rest.Testalume.Persistence;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace api_rest.Modules.Identity;

public sealed class JwtSettings(IConfiguration configuration)
{
    public string Issuer { get; } = configuration["Issuer"] ?? "testalume";
    public string Audience { get; } = configuration["Audience"] ?? "testalume-api";
    public SymmetricSecurityKey Key { get; } = CreateKey(configuration);

    private static SymmetricSecurityKey CreateKey(IConfiguration configuration)
    {
        var bytes = Encoding.UTF8.GetBytes(configuration["SecurityKey"]
            ?? throw new InvalidOperationException("A JWT signing key is required in SecurityKey."));
        return bytes.Length >= 32
            ? new SymmetricSecurityKey(bytes)
            : throw new InvalidOperationException("SecurityKey must contain at least 32 bytes.");
    }
}

public static class OpaqueToken
{
    public static string Create() => WebEncoders.Base64UrlEncode(RandomNumberGenerator.GetBytes(32));

    public static string Hash(string token) => Convert.ToBase64String(SHA256.HashData(Encoding.UTF8.GetBytes(token)));
}

public sealed class TokenService(TestalumeDbContext context, JwtSettings settings, TimeProvider time)
{
    public static readonly TimeSpan AccessLifetime = TimeSpan.FromMinutes(15);
    public static readonly TimeSpan SessionLifetime = TimeSpan.FromHours(8);

    public async Task<SessionTokensResponse> CreateSessionAsync(
        AppUser user, bool mfaSatisfied, bool enrollmentRequired, CancellationToken cancellationToken)
    {
        var now = time.GetUtcNow();
        var session = new AuthSession
        {
            UserId = user.Id,
            SecurityStamp = user.SecurityStamp!,
            CreatedAt = now,
            ExpiresAt = now + SessionLifetime,
            MfaSatisfied = mfaSatisfied
        };
        context.AuthSessions.Add(session);
        return await IssueAsync(session, enrollmentRequired, cancellationToken);
    }

    public async Task<SessionTokensResponse> RefreshAsync(string refreshToken, CancellationToken cancellationToken)
    {
        var hash = OpaqueToken.Hash(refreshToken);
        var stored = await context.RefreshTokens
            .Include(token => token.Session)
            .SingleOrDefaultAsync(token => token.TokenHash == hash, cancellationToken)
            ?? throw ApiException.Unauthorized();
        var session = stored.Session!;
        var now = time.GetUtcNow();

        var consumed = await context.RefreshTokens
            .Where(token => token.Id == stored.Id && token.ConsumedAt == null)
            .ExecuteUpdateAsync(set => set.SetProperty(token => token.ConsumedAt, now), cancellationToken);
        if (consumed == 0)
        {
            // Reutilização indica vazamento: a sessão inteira é revogada.
            await RevokeAsync(session.Id, cancellationToken);
            throw ApiException.Unauthorized();
        }

        var stamp = await context.Users
            .Where(user => user.Id == session.UserId)
            .Select(user => user.SecurityStamp)
            .SingleOrDefaultAsync(cancellationToken);
        if (session.RevokedAt is not null || session.ExpiresAt <= now || stamp != session.SecurityStamp)
        {
            throw ApiException.Unauthorized();
        }

        return await IssueAsync(session, false, cancellationToken);
    }

    public Task RevokeAsync(Guid sessionId, CancellationToken cancellationToken) =>
        context.AuthSessions
            .Where(session => session.Id == sessionId && session.RevokedAt == null)
            .ExecuteUpdateAsync(set => set.SetProperty(s => s.RevokedAt, time.GetUtcNow()), cancellationToken);

    private async Task<SessionTokensResponse> IssueAsync(
        AuthSession session, bool enrollmentRequired, CancellationToken cancellationToken)
    {
        var refreshToken = OpaqueToken.Create();
        context.RefreshTokens.Add(new RefreshToken { SessionId = session.Id, TokenHash = OpaqueToken.Hash(refreshToken) });
        await context.SaveChangesAsync(cancellationToken);

        var now = time.GetUtcNow();
        var expires = now + AccessLifetime < session.ExpiresAt ? now + AccessLifetime : session.ExpiresAt;
        var jwt = new JwtSecurityToken(
            settings.Issuer,
            settings.Audience,
            [
                new Claim(JwtRegisteredClaimNames.Sub, session.UserId.ToString()),
                new Claim("sid", session.Id.ToString()),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            ],
            now.UtcDateTime,
            expires.UtcDateTime,
            new SigningCredentials(settings.Key, SecurityAlgorithms.HmacSha256));

        return new SessionTokensResponse(
            "authenticated",
            new JwtSecurityTokenHandler().WriteToken(jwt),
            expires,
            refreshToken,
            session.ExpiresAt,
            enrollmentRequired);
    }
}
