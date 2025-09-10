namespace api_rest.Domain.Models;

public class Author
{
    public int Id { get; set; } = 0;
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Biography { get; set; } = string.Empty;
    public DateTime BirthDate { get; set; }
    public bool IsActive { get; set; } = true;

    // Relacionamento com o produto (um autor pode ter vários produtos)
    public IList<Product> Products { get; set; } = new List<Product>();
}