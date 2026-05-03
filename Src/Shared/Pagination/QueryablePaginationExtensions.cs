using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace WepAPI.Src.Shared.Pagination;

/// <summary>
/// Extensiones para agregar paginacion sobre consultas LINQ.
/// </summary>
public static class QueryablePaginationExtensions
{
    public static async Task<PagedResult<T>> ToPagedResultAsync<T>(
        this IQueryable<T> query,
        PaginationQuery pagination,
        CancellationToken cancellationToken = default)
    {
        var normalized = pagination.EnsureValid();

        var totalItems = await query.CountAsync(cancellationToken);
        var skip = (normalized.Page - 1) * normalized.PageSize;

        var items = await query
            .Skip(skip)
            .Take(normalized.PageSize)
            .ToListAsync(cancellationToken);

        return PagedResult<T>.Create(items, totalItems, normalized.Page, normalized.PageSize);
    }
}
