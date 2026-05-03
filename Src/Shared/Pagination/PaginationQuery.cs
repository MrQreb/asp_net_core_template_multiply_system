using System;

namespace WepAPI.Src.Shared.Pagination;

/// <summary>
/// Representa los parametros basicos de paginacion.
/// </summary>
/// <param name="Page">Numero de pagina basado en 1.</param>
/// <param name="PageSize">Cantidad de registros por pagina.</param>
public sealed record PaginationQuery(int Page = 1, int PageSize = 50)
{
    private const int MaxPageSize = 2000;
    private const int DefaultPageSize = 50;

    /// <summary>
    /// Normaliza los valores para que siempre sean validos.
    /// </summary>
    public PaginationQuery EnsureValid()
    {
        var page = Page < 1 ? 1 : Page;
        var pageSize = PageSize < 1 ? DefaultPageSize : Math.Min(PageSize, MaxPageSize);
        return this with { Page = page, PageSize = pageSize };
    }
}
