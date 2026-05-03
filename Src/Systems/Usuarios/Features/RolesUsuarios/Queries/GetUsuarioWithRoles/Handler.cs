using Microsoft.EntityFrameworkCore;
using WepAPI.Src.Usuarios.Infrastructure.Database;
namespace WepAPI.Src.Usuarios.Features.RolesUsuarios.Queries
{
    public class GetUsuarioWithRolesHandler
        : IQueryHandler<GetUsuarioWithRolesQuery, GetUsuarioWithRolesResponse>
    {
        private readonly UsuariosDbContext _db;

        public GetUsuarioWithRolesHandler(UsuariosDbContext db)
        {
            _db = db;
        }

        public async Task<GetUsuarioWithRolesResponse?> Handle(GetUsuarioWithRolesQuery query)
        {
            return await _db.Usuarios
                .AsNoTracking()
                .Where(u => u.Id == query.UsuarioId)
                .Select(u => new GetUsuarioWithRolesResponse
                {
                    Id = u.Id,
                    Nombre = u.NombreCompleto,
                    Usuario = u.Usuario,
                    Planta = u.Planta!.Nombre,
                    UrlImagen = u.UrlImagen ?? string.Empty,

                    Roles = u.RolesUsuarios
                        .Select(ur => new RolDto
                        {
                            Id = ur.Rol!.Id,
                            Nombre = ur.Rol.Nombre,
                            Descripcion = ur.Rol.Descripcion
                        })
                        .ToList()
                })
                .FirstOrDefaultAsync();
        }
    }
}