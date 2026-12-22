using System.ComponentModel.DataAnnotations;

namespace api_rest.Modules.Catalog.Api;

/// <summary>Dados utilizados para criar ou atualizar uma categoria.</summary>
public sealed record SaveCategoryResource
{
    [Required]
    [MaxLength(20)]
    public string Name { get; init; } = string.Empty;
}
