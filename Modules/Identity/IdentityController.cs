using api_rest.Testalume.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;

namespace api_rest.Modules.Identity;

[ApiController]
[Authorize(AuthenticationSchemes = IdentityModule.AuthenticationScheme)]
[Route("api/v1/identity")]
public sealed class IdentityController(
    AccountService accounts,
    SignInService signIn,
    TokenService tokens,
    TestalumeDbContext context) : ControllerBase
{
    public const string RateLimitPolicy = "identity";

    [HttpPost("registrations")]
    [AllowAnonymous, EnableRateLimiting(RateLimitPolicy)]
    public async Task<IActionResult> Register(EmailRequest request, CancellationToken cancellationToken)
    {
        await accounts.RegisterAsync(request.Email, cancellationToken);
        return Accepted();
    }

    [HttpPost("email-verifications/confirmations")]
    [AllowAnonymous, EnableRateLimiting(RateLimitPolicy)]
    public async Task<IActionResult> ConfirmEmail(EmailConfirmationRequest request, CancellationToken cancellationToken)
    {
        await accounts.ConfirmEmailAsync(request, cancellationToken);
        return NoContent();
    }

    [HttpPost("sessions")]
    [AllowAnonymous, EnableRateLimiting(RateLimitPolicy)]
    public async Task<IActionResult> CreateSession(CredentialsRequest request, CancellationToken cancellationToken) =>
        Ok(await signIn.SignInAsync(request, cancellationToken));

    [HttpPost("sessions/mfa")]
    [AllowAnonymous, EnableRateLimiting(RateLimitPolicy)]
    public async Task<SessionTokensResponse> CompleteMfa(MfaLoginRequest request, CancellationToken cancellationToken) =>
        await signIn.CompleteMfaAsync(request, cancellationToken);

    [HttpPost("sessions/current/refresh")]
    [AllowAnonymous, EnableRateLimiting(RateLimitPolicy)]
    public async Task<SessionTokensResponse> Refresh(RefreshRequest request, CancellationToken cancellationToken) =>
        await tokens.RefreshAsync(request.RefreshToken, cancellationToken);

    [HttpDelete("sessions/current")]
    public async Task<IActionResult> DeleteSession(CancellationToken cancellationToken)
    {
        await tokens.RevokeAsync(User.SessionId(), cancellationToken);
        return NoContent();
    }

    [HttpGet("me")]
    public async Task<MeResponse> Me(CancellationToken cancellationToken)
    {
        var userId = User.Id();
        var user = await context.Users.AsNoTracking().SingleAsync(u => u.Id == userId, cancellationToken);
        var roles = await context.ScopedRoleAssignments
            .Where(a => a.UserId == userId && a.RevokedAt == null)
            .OrderBy(a => a.Role)
            .Select(a => new RoleResponse(a.Role, a.ModuleKey))
            .ToListAsync(cancellationToken);
        return new MeResponse(userId.ToString(), user.Email!, user.TwoFactorEnabled, roles);
    }

    [HttpPost("me/mfa/totp")]
    public async Task<TotpEnrollmentResponse> StartTotp(CancellationToken cancellationToken) =>
        await signIn.StartTotpAsync(User.Id(), User.SessionId(), cancellationToken);

    [HttpPost("me/mfa/totp/confirmations")]
    [EnableRateLimiting(RateLimitPolicy)]
    public async Task<RecoveryCodesResponse> ConfirmTotp(CodeRequest request, CancellationToken cancellationToken) =>
        await signIn.ConfirmTotpAsync(User.Id(), User.SessionId(), request.Code, cancellationToken);

    [HttpPost("password-resets")]
    [AllowAnonymous, EnableRateLimiting(RateLimitPolicy)]
    public async Task<IActionResult> RequestPasswordReset(EmailRequest request, CancellationToken cancellationToken)
    {
        await accounts.RequestPasswordResetAsync(request.Email, cancellationToken);
        return Accepted();
    }

    [HttpPost("password-resets/confirmations")]
    [AllowAnonymous, EnableRateLimiting(RateLimitPolicy)]
    public async Task<IActionResult> ResetPassword(PasswordResetRequest request, CancellationToken cancellationToken)
    {
        await accounts.ResetPasswordAsync(request, cancellationToken);
        return NoContent();
    }
}
