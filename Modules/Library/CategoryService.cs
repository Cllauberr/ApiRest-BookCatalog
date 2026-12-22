using api_rest.Infrastructure.Api;
using api_rest.Modules.Authorization;
using api_rest.Modules.Authorization.Domain;
using api_rest.Modules.Library.Domain;
using api_rest.Testalume.Persistence;
using Microsoft.EntityFrameworkCore;

namespace api_rest.Modules.Library;

public sealed class CategoryService(TestalumeDbContext context, IAccessService access)
{
    public async Task<PageResponse<object>> ListAsync(
        string moduleKey, CategoryQuery query, Actor? actor, CancellationToken cancellationToken)
    {
        EnsureModule(moduleKey);
        if (query.IncludeUnpublished)
        {
            await EnsureManagerAsync(moduleKey, actor ?? throw ApiException.Unauthorized(), cancellationToken);
        }

        var page = await context.Categories.AsNoTracking()
            .Where(c => c.ModuleKey == moduleKey && (query.IncludeUnpublished || c.IsPublishable))
            .OrderBy(c => c.Name).ThenBy(c => c.Id)
            .ToPageAsync(query, cancellationToken);

        var items = page.Items
            .Select(c => query.IncludeUnpublished
                ? (object)ToAdminResponse(c)
                : new CategoryResponse(c.Id, c.Name, c.Slug, c.ParentCategoryId))
            .ToList();
        return new PageResponse<object>(items, page.Page, page.PageSize, page.HasNext);
    }

    public async Task<CategoryAdminResponse> CreateAsync(
        string moduleKey, CategoryRequest request, Actor actor, CancellationToken cancellationToken)
    {
        EnsureModule(moduleKey);
        await EnsureManagerAsync(moduleKey, actor, cancellationToken);
        var category = new Category
        {
            ModuleKey = moduleKey,
            Name = request.Name.Trim(),
            Slug = request.Slug,
            IsPublishable = request.IsPublishable
        };
        await SetParentAsync(category, request.ParentCategoryId, cancellationToken);
        context.Categories.Add(category);
        await context.SaveChangesAsync(cancellationToken);
        return ToAdminResponse(category);
    }

    public async Task<CategoryAdminResponse> UpdateAsync(
        string moduleKey, Guid categoryId, CategoryRequest request, Actor actor, CancellationToken cancellationToken)
    {
        EnsureModule(moduleKey);
        await EnsureManagerAsync(moduleKey, actor, cancellationToken);
        var category = await context.Categories
            .SingleOrDefaultAsync(c => c.Id == categoryId && c.ModuleKey == moduleKey, cancellationToken)
            ?? throw ApiException.NotFound();

        category.Name = request.Name.Trim();
        category.Slug = request.Slug;
        category.IsPublishable = request.IsPublishable;
        await SetParentAsync(category, request.ParentCategoryId, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
        return ToAdminResponse(category);
    }

    private static CategoryAdminResponse ToAdminResponse(Category c) =>
        new(c.Id, c.Name, c.Slug, c.ParentCategoryId, c.IsPublishable);

    private static void EnsureModule(string moduleKey)
    {
        if (!ModuleKeys.IsKnown(moduleKey))
        {
            throw ApiException.NotFound();
        }
    }

    private async Task EnsureManagerAsync(string moduleKey, Actor actor, CancellationToken cancellationToken)
    {
        if (!(await access.ScopeAsync(actor, Permissions.TaxonomyManage, cancellationToken)).Allows(moduleKey))
        {
            throw ApiException.Forbidden();
        }
    }

    private async Task SetParentAsync(Category category, Guid? parentId, CancellationToken cancellationToken)
    {
        var parents = await context.Categories.AsNoTracking()
            .Where(c => c.ModuleKey == category.ModuleKey)
            .ToDictionaryAsync(c => c.Id, c => c.ParentCategoryId, cancellationToken);

        var visited = new HashSet<Guid> { category.Id };
        for (var current = parentId; current is { } id; current = parents[id])
        {
            if (!parents.ContainsKey(id) || !visited.Add(id))
            {
                throw ApiException.Invalid("The parent category must exist in the module and must not form a cycle.");
            }
        }

        category.ParentCategoryId = parentId;
    }
}
