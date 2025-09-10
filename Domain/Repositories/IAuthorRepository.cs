using api_rest.Domain.Models;

namespace api_rest.Domain.Repositories;

public interface IAuthorRepository
{
    Task<IEnumerable<Author>> ListAsync();
    Task<Author?> FindByIdAsync(string name);
    Task AddAsync(Author author);
    void Update(Author author);
    void Remove(Author author);
}