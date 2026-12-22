using System.Linq;
using System.Threading.Tasks;
using api_rest.Domain.Models;
using api_rest.Domain.Helpers;
using System.Collections.Generic;
using api_rest.Domain.Repositories;
using api_rest.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using System.Threading;

namespace api_rest.Persistence.Repositories
{
    public class ProductRepository : BaseRepository, IProductRepository
    {
        public ProductRepository(AppDbContext context) : base(context){ }

        public async Task<IEnumerable<Product>> ListAsync(CancellationToken cancellationToken)
        {
            return await _context.Products
                .AsNoTracking()
                .Include(product => product.Category)
                .ToListAsync(cancellationToken);
        }
        
        public async Task<IEnumerable<Product>> FindByPlatformAsync(EUnitOfBook book, CancellationToken cancellationToken)
        {
            return await _context.Products
                .AsNoTracking()
                .Include(product => product.Category)
                .Where(product => product.UnitOfBook == book)
                .ToListAsync(cancellationToken);
        }

        public async Task<Product?> FindByIdAsync(int id, CancellationToken cancellationToken)
        {
            return await _context.Products
                .AsNoTracking()
                .Include(product => product.Category)
                .FirstOrDefaultAsync(product => product.Id == id, cancellationToken);
        }
    }

}
