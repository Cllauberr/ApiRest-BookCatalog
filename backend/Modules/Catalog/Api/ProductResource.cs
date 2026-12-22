namespace api_rest.Modules.Catalog.Api;

/// <summary>Representa um produto ou livro retornado pela API.</summary>
public sealed record ProductResource
{
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public int QuantityInPackage { get; init; }
    public string UnitOfBook { get; init; } = string.Empty;
    public CategoryResource Category { get; init; } = null!;
}
