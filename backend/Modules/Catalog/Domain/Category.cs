using System.Collections.Generic;

namespace api_rest.Modules.Catalog.Domain;

public class Category
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public IList<Product> Products { get; set; } = new List<Product>();
}

