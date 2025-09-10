namespace api_rest.Resources;

public class ProductResource
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int QuantityInPackage { get; set; }
    public string UnitOfBook { get; set; } = string.Empty;
    public CategoryResource Category { get; set; } = null!;
}
