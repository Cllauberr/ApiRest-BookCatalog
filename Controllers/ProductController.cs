using AutoMapper;
using api_rest.Resources;
using api_rest.Domain.Models;
using api_rest.Domain.Helpers;
using api_rest.Domain.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace api_rest.Controllers;

[Route("api/[controller]")]
[Authorize]
[ApiController]
[Produces("application/json")]
public class ProductController : ControllerBase
{
    private readonly IProductService _productService;
    private readonly IMapper _mapper;

    public ProductController(IProductService productService, IMapper mapper)
    {
        _productService = productService;
        _mapper = mapper;
    }

    /// <summary>
    /// Obtém todos os produtos/livros
    /// </summary>
    /// <returns>Lista de produtos</returns>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<ProductResource>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IEnumerable<ProductResource>> ListAsync()
    {
        var products = await _productService.ListAsync();
        var resources = _mapper.Map<IEnumerable<Product>, IEnumerable<ProductResource>>(products);

        return resources;
    }
    
    /// <summary>
    /// Obtém um produto específico por ID
    /// </summary>
    /// <param name="id">ID do produto</param>
    /// <returns>Produto encontrado</returns>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ProductResource), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> FindByIdAsync(int id)
    {
        var product = await _productService.FindByIdAsync(id);
        if (product == null)
            return NotFound();

        var resource = _mapper.Map<Product, ProductResource>(product);
        return Ok(resource);
    }

    /// <summary>
    /// Busca produtos por tipo/gênero de livro
    /// </summary>
    /// <param name="bookType">Tipo do livro (1=Fantasia, 2=Romance, 3=Suspense)</param>
    /// <returns>Lista de produtos do tipo especificado</returns>
    [HttpGet("by-type/{bookType}")]
    [ProducesResponseType(typeof(IEnumerable<ProductResource>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IEnumerable<ProductResource>> FindByPlatformAsync(EUnitOfBook bookType)
    {
        var products = await _productService.FindByPlatformAsync(bookType);
        var resources = _mapper.Map<IEnumerable<Product>, IEnumerable<ProductResource>>(products);

        return resources;
    }
}
