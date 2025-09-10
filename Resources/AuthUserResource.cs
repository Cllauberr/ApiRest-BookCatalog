using System.ComponentModel.DataAnnotations;

namespace api_rest.Resources;

public class AuthUserResource
{
    [Required]
    [MaxLength(20)]
    public string Login { get; set; } = string.Empty;

    [Required]
    [MaxLength(10)]
    public string Password { get; set; } = string.Empty;
}
