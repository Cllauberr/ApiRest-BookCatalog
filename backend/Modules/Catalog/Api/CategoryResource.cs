namespace api_rest.Modules.Catalog.Api;

/// <summary>Representa uma categoria retornada pela API.</summary>
public sealed record CategoryResource
{
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;
}
