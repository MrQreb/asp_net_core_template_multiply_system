using Microsoft.EntityFrameworkCore;
using WepAPI.Src.Systems.Usuarios.Modules.Usuario.Entities;
using WepAPI.Src.Usuarios.Features.Autenticacion.Interfaces;
using WepAPI.Src.Usuarios.Infrastructure.Database;

namespace WepAPI.Src.Usuarios.Features.Autenticacion.Repositories
{
    public class AutenticacionRepository : IAutenticacionRepository
    {
        private readonly UsuariosDbContext _db;

        public AutenticacionRepository(UsuariosDbContext db)
        {
            _db = db;
        }

        public async Task<UsuarioEntity?> GetByUsuarioAsync(string usuario)
        {
            return await _db.Usuarios
                .Include(u => u.Planta)
                .FirstOrDefaultAsync(u => u.Usuario == usuario);
        }
    }
}