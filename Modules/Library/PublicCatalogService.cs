using api_rest.Infrastructure.Api;
using api_rest.Modules.Library.Domain;
using api_rest.Testalume.Persistence;
using Microsoft.EntityFrameworkCore;

namespace api_rest.Modules.Library;

/// <summary>Leitura pública: apenas a versão publicada vigente de recurso ativo em categoria publicável.</summary>
public sealed class PublicCatalogService(TestalumeDbContext context)
{
    public async Task<PageResponse<ResourceListItemResponse>> SearchAsync(
        SearchQuery query, CancellationToken cancellationToken)
    {
        var rows = Published();
        if (!string.IsNullOrWhiteSpace(query.Q))
        {
            var pattern = $"%{query.Q.Trim().Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_")}%";
            rows = rows.Where(x => EF.Functions.ILike(x.Version.Title, pattern, "\\")
                || EF.Functions.ILike(x.Version.Summary!, pattern, "\\"));
        }

        if (query.ModuleKey is { } module)
        {
            rows = rows.Where(x => x.Resource.ModuleKey == module);
        }

        if (query.CategoryId is { } category)
        {
            rows = rows.Where(x => x.Resource.CategoryId == category);
        }

        if (query.Language is { } language)
        {
            rows = rows.Where(x => x.Version.Language == language);
        }

        rows = query.Sort == "titleAsc"
            ? rows.OrderBy(x => x.Version.Title).ThenBy(x => x.Resource.Id)
            : rows.OrderByDescending(x => x.Version.PublishedAt).ThenBy(x => x.Resource.Id);

        var page = await rows.ToPageAsync(query, cancellationToken);
        return new PageResponse<ResourceListItemResponse>(
            page.Items.Select(ToListItem).ToList(), page.Page, page.PageSize, page.HasNext);
    }

    public async Task<ResourceResponse> GetAsync(Guid resourceId, CancellationToken cancellationToken)
    {
        var row = await Published().SingleOrDefaultAsync(x => x.Resource.Id == resourceId, cancellationToken)
            ?? throw ApiException.NotFound();
        var item = ToListItem(row);
        return new ResourceResponse(
            item.ResourceId, item.ModuleKey, item.Category, item.Version,
            ContentMapper.Details(row.Version), ContentMapper.Sources(row.Version));
    }

    private IQueryable<PublishedRow> Published() =>
        from resource in context.Resources.AsNoTracking()
        join version in context.ResourceVersions.AsNoTracking()
            on new { Id = resource.Id, Number = resource.PublishedVersionNumber }
            equals new { Id = version.ResourceId, Number = (int?)version.Number }
        where resource.Availability == Availability.Active && resource.Category!.IsPublishable
        select new PublishedRow { Resource = resource, Category = resource.Category!, Version = version };

    private static ResourceListItemResponse ToListItem(PublishedRow row) => new(
        row.Resource.Id,
        row.Resource.ModuleKey,
        new CategoryResponse(row.Category.Id, row.Category.Name, row.Category.Slug, row.Category.ParentCategoryId),
        new PublicVersionResponse(
            row.Version.Number, row.Version.Title, row.Version.Slug, row.Version.Summary, row.Version.Language,
            row.Version.PublishedAt!.Value));

    private sealed class PublishedRow
    {
        public required CatalogResource Resource { get; init; }
        public required Category Category { get; init; }
        public required ResourceVersion Version { get; init; }
    }
}
