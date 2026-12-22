using System.Threading.Tasks;
using api_rest.Domain.Models;
using api_rest.Domain.Helpers;
using api_rest.Domain.Services;
using System.Collections.Generic;
using System.Threading;
using api_rest.Domain.Repositories;

namespace api_rest.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepository;

        public ProductService(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }
       
        public async Task<IEnumerable<Product>> ListAsync(CancellationToken cancellationToken)
        {
            return await _productRepository.ListAsync(cancellationToken);
        }

        public async Task<Product?> FindByIdAsync(int id, CancellationToken cancellationToken)
        {
            return await _productRepository.FindByIdAsync(id, cancellationToken);
        }

        public async Task<IEnumerable<Product>> FindByPlatformAsync(EUnitOfBook platform, CancellationToken cancellationToken)
        {
            return await _productRepository.FindByPlatformAsync(platform, cancellationToken);
        }

    }
}
