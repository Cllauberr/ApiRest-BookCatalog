using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using api_rest.Modules.Catalog.Domain;
using api_rest.Persistence.Context;
using api_rest.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using System.Threading;

namespace api_rest.Modules.Catalog.Infrastructure
{
    public class CategoryRepository : BaseRepository, ICategoryRepository
    {
        public CategoryRepository(AppDbContext context) : base(context) { }

        public async Task<IEnumerable<Category>> ListAsync(CancellationToken cancellationToken)
        {
            return await _context.Categories.AsNoTracking().ToListAsync(cancellationToken);
        }

        public async Task AddAsync(Category category, CancellationToken cancellationToken)
        {
            await _context.Categories.AddAsync(category, cancellationToken);
        }

        public async Task<Category?> FindByIdAsync(int id, CancellationToken cancellationToken)
        {
            return await _context.Categories.FirstOrDefaultAsync(
                category => category.Id == id,
                cancellationToken);
        }

        public async Task<IEnumerable<Category>> FindByNameAsync(string name, CancellationToken cancellationToken)
        {
            return await _context.Categories
                .AsNoTracking()
                .Where(category => EF.Functions.Like(category.Name, $"%{name}%"))
                .ToListAsync(cancellationToken);
        }

        public void Update(Category category)
        {
            _context.Categories.Update(category);
        }

        public void Remove(Category category)
        {
            _context.Categories.Remove(category);
        }
    }
}
