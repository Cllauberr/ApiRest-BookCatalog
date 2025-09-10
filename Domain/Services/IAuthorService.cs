using api_rest.Domain.Models;
using api_rest.Domain.Communication;

namespace api_rest.Domain.Services;

public interface IAuthorService
{
    Task<IEnumerable<Author>> ListAsync();
    Task<Author?> FindByIdAsync(int id);
    Task<IEnumerable<Author>> FindByNameAsync(string name);
    Task<SaveAuthorResponse> SaveAsync(Author author);
    Task<SaveAuthorResponse> UpdateAsync(int id, Author author);
    Task<SaveAuthorResponse> DeleteAsync(int id);
}