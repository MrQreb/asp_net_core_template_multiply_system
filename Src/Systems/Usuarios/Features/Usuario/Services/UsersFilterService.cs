using WepAPI.Src.Shared.Pagination;
using WepAPI.Src.Systems.Usuarios.Repositories;
using WepAPI.Src.Usuarios.Features.Users.Dtos;
using WepAPI.Src.WEP.Modules.Users.Dtos;

namespace WepAPI.Src.Systems.Usuarios.Services;

/// <summary>
/// Servicio para consultas filtradas de usuarios.
/// </summary>
public class UsersFilterService
{
    private readonly IUsuarioFiltersRepository _repo;

    public UsersFilterService(IUsuarioFiltersRepository repo)
    {
        _repo = repo;
    }

    /// <summary>
    /// Metodo que pagina los usuarios en base a filtros, query de paginacion y un token de cancelacion
    /// </summary>
    /// <param name="filters"></param>
    /// <param name="pagination"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    public async Task<PagedResult<UsuarioResponseDto>> FindByFiltersPagedAsync(
        UsuarioFilterDto filters,
        PaginationQuery pagination,
        CancellationToken cancellationToken = default
    )
    {
        var page = await _repo.FilterPagedAsync(filters, pagination, cancellationToken);
        return page.Map(UsuarioResponseDto.FromEntity);
    }
}
