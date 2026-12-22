using System.ComponentModel.DataAnnotations;

namespace api_rest.Modules.Identity.Api;

/// <summary>Credenciais utilizadas para autenticar um usuário.</summary>
public sealed record AuthUserResource
{
    [Required]
    [MaxLength(20)]
    public string Login { get; init; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string Password { get; init; } = string.Empty;
}
