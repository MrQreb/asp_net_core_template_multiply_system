using System;
using System.Collections.Generic;
using System.Linq;

namespace WepAPI.Src.Shared.Pagination;

/// <summary>
/// Representa un resultado paginado generico.
/// </summary>
/// <typeparam name="T">Tipo de elemento contenido en la pagina.</typeparam>
public sealed class PagedResult<T>
{
    public required IReadOnlyList<T> Items { get; init; }
    public int Page { get; init; }
    public int PageSize { get; init; }
    public int TotalItems { get; init; }
    public int TotalPages { get; init; }
    public bool HasNext => Page < TotalPages;
    public bool HasPrevious => Page > 1;

    private PagedResult()
    {
    }

    public static PagedResult<T> Create(IReadOnlyList<T> items, int totalItems, int page, int pageSize)
    {
        var safePageSize = Math.Max(1, pageSize);
        var totalPages = totalItems == 0 ? 1 : (int)Math.Ceiling(totalItems / (double)safePageSize);

        return new PagedResult<T>
        {
            Items = items,
            Page = page,
            PageSize = safePageSize,
            TotalItems = totalItems,
            TotalPages = totalPages
        };
    }

    /// <summary>
    /// Permite transformar los elementos manteniendo los metadatos.
    /// </summary>
    public PagedResult<TResult> Map<TResult>(Func<T, TResult> map)
    {
        var mappedItems = Items.Select(map).ToList();
        return new PagedResult<TResult>
        {
            Items = mappedItems,
            Page = Page,
            PageSize = PageSize,
            TotalItems = TotalItems,
            TotalPages = TotalPages
        };
    }
}
