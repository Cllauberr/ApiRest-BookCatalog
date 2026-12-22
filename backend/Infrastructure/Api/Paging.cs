using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace api_rest.Infrastructure.Api;

public class PageQuery
{
    [Range(1, 100_000)]
    public int Page { get; init; } = 1;

    [Range(1, 100)]
    public int PageSize { get; init; } = 20;
}

public sealed record PageResponse<T>(IReadOnlyList<T> Items, int Page, int PageSize, bool HasNext);

public static class PagingExtensions
{
    public static async Task<PageResponse<T>> ToPageAsync<T>(
        this IQueryable<T> query, PageQuery page, CancellationToken cancellationToken)
    {
        // Um registro extra indica se há próxima página sem um COUNT.
        var items = await query
            .Skip((page.Page - 1) * page.PageSize)
            .Take(page.PageSize + 1)
            .ToListAsync(cancellationToken);
        var hasNext = items.Count > page.PageSize;
        if (hasNext)
        {
            items.RemoveAt(items.Count - 1);
        }

        return new PageResponse<T>(items, page.Page, page.PageSize, hasNext);
    }
}
