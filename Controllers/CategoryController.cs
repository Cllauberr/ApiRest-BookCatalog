using api_rest.Mapping;
using api_rest.Resources;
using api_rest.Extensions;
using api_rest.Domain.Models;
using Microsoft.AspNetCore.Mvc;
using api_rest.Domain.Services;
using Microsoft.AspNetCore.Authorization;

namespace api_rest.Controllers;

[Route("api/[controller]")]
[Authorize]
[ApiController]
[Produces("application/json")]
public class CategoryController : ControllerBase
{
    private readonly ICategoryService _categoryService;

    public CategoryController(ICategoryService categoryService)
    {
        _categoryService = categoryService;
    }

    /// <summary>
    /// Obtém todas as categorias
    /// </summary>
    /// <returns>Lista de categorias</returns>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<CategoryResource>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IEnumerable<CategoryResource>> GetAllAsync(CancellationToken cancellationToken)
    {
        var categories = await _categoryService.ListAsync(cancellationToken);
        return categories.Select(ApiMapper.ToResource);
    }

    /// <summary>
    /// Cria uma nova categoria
    /// </summary>
    /// <param name="resource">Dados da categoria a ser criada</param>
    /// <param name="cancellationToken">Token para cancelar a operação.</param>
    /// <returns>Categoria criada</returns>
    [HttpPost]
    [ProducesResponseType(typeof(CategoryResource), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> PostAsync(
        [FromBody] SaveCategoryResource resource,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState.GetErrorMessages());

        var category = ApiMapper.ToModel(resource);
        var result = await _categoryService.SaveAsync(category, cancellationToken);

        if (!result.Success)
            return BadRequest(result.Message);

        var categoryResource = ApiMapper.ToResource(result.Category!);
        return Created(
            $"/api/Category/{categoryResource.Id}",
            categoryResource);
    }

    /// <summary>
    /// Obtém uma categoria específica por ID
    /// </summary>
    /// <param name="id">ID da categoria</param>
    /// <param name="cancellationToken">Token para cancelar a operação.</param>
    /// <returns>Categoria encontrada</returns>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(CategoryResource), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        var category = await _categoryService.FindByIdAsync(id, cancellationToken);
        if (category == null)
            return CategoryNotFound(id);

        return Ok(ApiMapper.ToResource(category));
    }

    /// <summary>
    /// Busca categorias por nome
    /// </summary>
    /// <param name="name">Nome ou parte do nome da categoria</param>
    /// <param name="cancellationToken">Token para cancelar a operação.</param>
    /// <returns>Lista de categorias que contêm o nome especificado</returns>
    [HttpGet("search/{name}")]
    [ProducesResponseType(typeof(IEnumerable<CategoryResource>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IEnumerable<CategoryResource>> GetByNameOfBookAsync(
        string name,
        CancellationToken cancellationToken)
    {
        var categories = await _categoryService.FindByNameAsync(name, cancellationToken);
        return categories.Select(ApiMapper.ToResource);
    }

    /// <summary>
    /// Atualiza uma categoria existente
    /// </summary>
    /// <param name="id">ID da categoria a ser atualizada</param>
    /// <param name="resource">Novos dados da categoria</param>
    /// <param name="cancellationToken">Token para cancelar a operação.</param>
    /// <returns>Categoria atualizada</returns>
    [HttpPut("{id}")]
    [ProducesResponseType(typeof(CategoryResource), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> PutAsync(
        int id,
        [FromBody] SaveCategoryResource resource,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState.GetErrorMessages());

        var category = ApiMapper.ToModel(resource);
        var result = await _categoryService.UpdateAsync(id, category, cancellationToken);

        if (!result.Success)
        {
            if (result.Message == "Category not found.")
                return CategoryNotFound(id);

            return BadRequest(result.Message);
        }

        return Ok(ApiMapper.ToResource(result.Category!));
    }

    /// <summary>
    /// Remove uma categoria
    /// </summary>
    /// <param name="id">ID da categoria a ser removida</param>
    /// <param name="cancellationToken">Token para cancelar a operação.</param>
    /// <returns>Categoria removida</returns>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> DeleteAsync(int id, CancellationToken cancellationToken)
    {
        var result = await _categoryService.DeleteAsync(id, cancellationToken);

        if (!result.Success)
        {
            if (result.Message == "Category not found.")
                return CategoryNotFound(id);

            return BadRequest(result.Message);
        }

        return NoContent();
    }

    private NotFoundObjectResult CategoryNotFound(int id)
    {
        return NotFound(new ProblemDetails
        {
            Status = StatusCodes.Status404NotFound,
            Title = "Categoria não encontrada",
            Detail = $"Nenhuma categoria existe com o ID {id}.",
            Instance = HttpContext.Request.Path
        });
    }
}
