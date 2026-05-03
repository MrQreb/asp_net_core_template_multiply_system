using Microsoft.EntityFrameworkCore;
using WepAPI.Src.Shared.Pagination;
using WepAPI.Src.Systems.Usuarios.Modules.Usuario.Entities;
using WepAPI.Src.Systems.Usuarios.Repositories;
using WepAPI.Src.Usuarios.Features.Users.Dtos;
using WepAPI.Src.Usuarios.Infrastructure.Database;

namespace WepAPI.Src.WEP.Modules.Usuario.Repositories;

/// <summary>
/// Implementacion de consultas filtradas para usuarios.
/// </summary>
public class UsuarioFiltersRepository : IUsuarioFiltersRepository
{
    private readonly UsuariosDbContext _db;

    public UsuarioFiltersRepository(UsuariosDbContext db)
    {
        _db = db;
    }

    public Task<PagedResult<UsuarioEntity>> FilterPagedAsync(UsuarioFilterDto filters, PaginationQuery pagination, CancellationToken cancellationToken = default)
    {
        var query = BuildFilteredQuery(filters)
            .OrderBy(u => u.Id);

        return query.ToPagedResultAsync(pagination, cancellationToken);
    }

    private IQueryable<UsuarioEntity> BuildFilteredQuery(UsuarioFilterDto filters)
    {
        var query = _db.Usuarios.AsQueryable()
        .Include(u => u.Planta)
        .AsQueryable();

        if (filters.EstaActivo.HasValue)
        {
            query = query.Where(u => u.EstaActivo == filters.EstaActivo.Value);
        }

        if (filters.EstaEliminado.HasValue)
        {
            query = query.Where(u => u.EstaEliminado == filters.EstaEliminado.Value);
        }
       if (!filters.EstaEliminado.HasValue)
        {
            query = query.Where(u => !u.EstaEliminado);
        }

        if (filters.Turno.HasValue)
        {
            query = query.Where(u => u.Turno == filters.Turno.Value);
        }

        if (!string.IsNullOrWhiteSpace(filters.Nombre))
        {
            var nombre = filters.Nombre.Trim().ToLower();
            query = query.Where(u => u.NombreCompleto.ToLower().Contains(nombre));
        }

        if (!string.IsNullOrWhiteSpace(filters.Correo))
        {
            var correo = filters.Correo.Trim().ToLower();
            query = query.Where(u => u.Correo != null && u.Correo.ToLower().Contains(correo));
        }

        if (!string.IsNullOrWhiteSpace(filters.NombrePlanta))
        {
            var nombrePlanta = filters.NombrePlanta.Trim().ToLower();

            query = query.Where(u =>
                u.Planta != null &&
                u.Planta.Nombre.ToLower().Contains(nombrePlanta)
            );
        }



        return query;
    }
}
