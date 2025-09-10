using AutoMapper;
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
    private readonly IMapper _mapper;

    public CategoryController(ICategoryService categoryService, IMapper mapper)
    {
        _categoryService = categoryService;
        _mapper = mapper;
    }

    /// <summary>
    /// Obtém todas as categorias
    /// </summary>
    /// <returns>Lista de categorias</returns>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<CategoryResource>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IEnumerable<CategoryResource>> GetAllAsync()
    {
        var categories = await _categoryService.ListAsync();
        var resources = _mapper.Map<IEnumerable<Category>, IEnumerable<CategoryResource>>(categories);

        return resources;
    }

    /// <summary>
    /// Cria uma nova categoria
    /// </summary>
    /// <param name="resource">Dados da categoria a ser criada</param>
    /// <returns>Categoria criada</returns>
    [HttpPost]
    [ProducesResponseType(typeof(CategoryResource), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> PostAsync([FromBody] SaveCategoryResource resource)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState.GetErrorMessages());

        var category = _mapper.Map<SaveCategoryResource, Category>(resource);
        var result = await _categoryService.SaveAsync(category);

        if (!result.Success)
            return BadRequest(result.Message);

        var categoryResource = _mapper.Map<Category, CategoryResource>(result.Category!);

        return Ok(categoryResource);
    }

    /// <summary>
    /// Obtém uma categoria específica por ID
    /// </summary>
    /// <param name="id">ID da categoria</param>
    /// <returns>Categoria encontrada</returns>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(CategoryResource), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetByIdAsync(int id)
    {
        var category = await _categoryService.FindByIdAsync(id);
        if (category == null)
            return NotFound();

        var resources = _mapper.Map<Category, CategoryResource>(category);
        return Ok(resources);
    }

    /// <summary>
    /// Busca categorias por nome
    /// </summary>
    /// <param name="name">Nome ou parte do nome da categoria</param>
    /// <returns>Lista de categorias que contêm o nome especificado</returns>
    [HttpGet("search/{name}")]
    [ProducesResponseType(typeof(IEnumerable<CategoryResource>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IEnumerable<CategoryResource>> GetByNameOfBookAsync(string name)
    {
        var categories = await _categoryService.FindByNameAsync(name);
        var resources = _mapper.Map<IEnumerable<Category>, IEnumerable<CategoryResource>>(categories);

        return resources;
    }

    /// <summary>
    /// Atualiza uma categoria existente
    /// </summary>
    /// <param name="id">ID da categoria a ser atualizada</param>
    /// <param name="resource">Novos dados da categoria</param>
    /// <returns>Categoria atualizada</returns>
    [HttpPut("{id}")]
    [ProducesResponseType(typeof(CategoryResource), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> PutAsync(int id, [FromBody] SaveCategoryResource resource)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState.GetErrorMessages());

        var category = _mapper.Map<SaveCategoryResource, Category>(resource);
        var result = await _categoryService.UpdateAsync(id, category);

        if (!result.Success)
            return BadRequest(result.Message);

        var categoryResource = _mapper.Map<Category, CategoryResource>(result.Category!);
        return Ok(categoryResource);
    }

    /// <summary>
    /// Remove uma categoria
    /// </summary>
    /// <param name="id">ID da categoria a ser removida</param>
    /// <returns>Categoria removida</returns>
    [HttpDelete("{id}")]
    [ProducesResponseType(typeof(CategoryResource), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> DeleteAsync(int id)
    {
        var result = await _categoryService.DeleteAsync(id);

        if (!result.Success)
            return BadRequest(result.Message);

        var categoryResource = _mapper.Map<Category, CategoryResource>(result.Category!);
        return Ok(categoryResource);
    }
}
