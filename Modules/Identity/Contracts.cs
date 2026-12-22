using System.ComponentModel.DataAnnotations;

namespace api_rest.Modules.Identity;

/// <summary>E-mail da conta.</summary>
public sealed record EmailRequest
{
    [Required, EmailAddress, MaxLength(254)]
    public required string Email { get; init; }
}

/// <summary>Token recebido por e-mail e a senha que a conta passará a usar.</summary>
public sealed record EmailConfirmationRequest
{
    [Required, MaxLength(2048)]
    public required string Token { get; init; }

    [Required, MinLength(12), MaxLength(128)]
    public required string Password { get; init; }
}

/// <summary>Redefinição de senha com token de uso único.</summary>
public sealed record PasswordResetRequest
{
    [Required, MaxLength(2048)]
    public required string Token { get; init; }

    [Required, MinLength(12), MaxLength(128)]
    public required string NewPassword { get; init; }
}

/// <summary>Credenciais de login.</summary>
public sealed record CredentialsRequest
{
    [Required, MaxLength(254)]
    public required string Email { get; init; }

    [Required, MaxLength(128)]
    public required string Password { get; init; }
}

/// <summary>Segundo passo do login.</summary>
public sealed record MfaLoginRequest
{
    [Required, MaxLength(2048)]
    public required string ChallengeToken { get; init; }

    [Required, MaxLength(64)]
    public required string Code { get; init; }

    [Required, AllowedValues("totp", "recoveryCode")]
    public required string Method { get; init; }
}

/// <summary>Refresh token rotativo, enviado somente pelo BFF.</summary>
public sealed record RefreshRequest
{
    [Required, MaxLength(2048)]
    public required string RefreshToken { get; init; }
}

/// <summary>Código TOTP.</summary>
public sealed record CodeRequest
{
    [Required, MaxLength(64)]
    public required string Code { get; init; }
}

/// <summary>Tokens entregues ao BFF.</summary>
public sealed record SessionTokensResponse(
    string Status,
    string AccessToken,
    DateTimeOffset AccessTokenExpiresAt,
    string RefreshToken,
    DateTimeOffset RefreshTokenExpiresAt,
    bool MfaEnrollmentRequired);

/// <summary>Desafio devolvido quando a conta exige segundo fator.</summary>
public sealed record MfaChallengeResponse(string Status, string ChallengeToken, DateTimeOffset ExpiresAt);

/// <summary>Papel ativo do usuário.</summary>
public sealed record RoleResponse(string Role, string? ModuleKey);

/// <summary>Identidade atual.</summary>
public sealed record MeResponse(string UserId, string Email, bool MfaEnabled, IReadOnlyList<RoleResponse> Roles);

/// <summary>Segredo TOTP exibido uma única vez.</summary>
public sealed record TotpEnrollmentResponse(string SharedKey, string AuthenticatorUri);

/// <summary>Códigos de recuperação exibidos uma única vez.</summary>
public sealed record RecoveryCodesResponse(IReadOnlyList<string> RecoveryCodes);
