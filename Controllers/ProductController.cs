using api_rest.Mapping;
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

    public ProductController(IProductService productService)
    {
        _productService = productService;
    }

    /// <summary>
    /// Obtém todos os produtos/livros
    /// </summary>
    /// <returns>Lista de produtos</returns>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<ProductResource>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IEnumerable<ProductResource>> ListAsync(CancellationToken cancellationToken)
    {
        var products = await _productService.ListAsync(cancellationToken);
        return products.Select(ApiMapper.ToResource);
    }
    
    /// <summary>
    /// Obtém um produto específico por ID
    /// </summary>
    /// <param name="id">ID do produto</param>
    /// <param name="cancellationToken">Token para cancelar a operação.</param>
    /// <returns>Produto encontrado</returns>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ProductResource), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> FindByIdAsync(int id, CancellationToken cancellationToken)
    {
        var product = await _productService.FindByIdAsync(id, cancellationToken);
        if (product == null)
            return NotFound(new ProblemDetails
            {
                Status = StatusCodes.Status404NotFound,
                Title = "Produto não encontrado",
                Detail = $"Nenhum produto existe com o ID {id}.",
                Instance = HttpContext.Request.Path
            });

        return Ok(ApiMapper.ToResource(product));
    }

    /// <summary>
    /// Busca produtos por tipo/gênero de livro
    /// </summary>
    /// <param name="bookType">Tipo do livro (1=Fantasia, 2=Romance, 3=Suspense)</param>
    /// <param name="cancellationToken">Token para cancelar a operação.</param>
    /// <returns>Lista de produtos do tipo especificado</returns>
    [HttpGet("by-type/{bookType}")]
    [ProducesResponseType(typeof(IEnumerable<ProductResource>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IEnumerable<ProductResource>> FindByPlatformAsync(
        EUnitOfBook bookType,
        CancellationToken cancellationToken)
    {
        var products = await _productService.FindByPlatformAsync(bookType, cancellationToken);
        return products.Select(ApiMapper.ToResource);
    }
}
