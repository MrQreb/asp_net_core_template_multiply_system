using WepAPI.Src.Systems.Usuarios.Modules.Usuario.Entities;
using WepAPI.Src.Usuarios.Features.Users.Dtos;
using WepAPI.Src.Shared.Pagination;

namespace WepAPI.Src.Systems.Usuarios.Repositories;

/// <summary>
/// Operaciones de consulta con filtros para usuarios.
/// </summary>
public interface IUsuarioFiltersRepository
{
    Task<PagedResult<UsuarioEntity>> FilterPagedAsync(UsuarioFilterDto filters, PaginationQuery pagination, CancellationToken cancellationToken = default);
}
