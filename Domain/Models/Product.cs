using api_rest.Domain.Helpers;

namespace api_rest.Domain.Models;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public short QuantityInPackage { get; set; }
    public EUnitOfBook UnitOfBook { get; set; }
    public int CategoryId { get; set; }
    public Category Category { get; set; } = null!;
    public int? AuthorId { get; set; }
    public Author? Author { get; set; } = null!;
}
