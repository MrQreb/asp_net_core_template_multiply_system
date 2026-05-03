using Microsoft.EntityFrameworkCore;
using WepAPI.Src.Wep.Features.RolesUsuarios.Entities;
using WepAPI.Src.Wep.Features.RolesUsuarioss.Interfaces;
using WepAPI.Src.Wep.Infrastructure.Database;

namespace WepAPI.Src.Wep.Features.Rol.Repositories
{
    public class RolesUsuarioRepository : IRolesUsuarioRepository
    {
        private readonly WepDbContext _context;

        public RolesUsuarioRepository(WepDbContext context)
        {
            _context = context;
        }
        public async Task<List<RolesUsuariosEntity>> GetRolesByUsuarioId(int usuarioId)
        {
            return await _context.RolesUsuarios
                .Where(ru => ru.UsuarioId == usuarioId)
                .Include(ru => ru.Rol)
                .ToListAsync();
        }
        public async Task<RolesUsuariosEntity> AddRoleToUsuario(int usuarioId, int rolId)
        {
            var exists = await Exists(usuarioId, rolId);

            if (exists)
                throw new Exception("El usuario ya tiene este rol");

            var entity = new RolesUsuariosEntity
            {
                UsuarioId = usuarioId,
                RolId = rolId
            };

            await _context.RolesUsuarios.AddAsync(entity);

            return entity;
        }
        public async Task RemoveRoleFromUsuario(int usuarioId, int rolId)
        {
            var entity = await _context.RolesUsuarios
                .FirstOrDefaultAsync(ru => ru.UsuarioId == usuarioId && ru.RolId == rolId);

            if (entity == null)
                throw new Exception("Relación no encontrada");

            _context.RolesUsuarios.Remove(entity);
        }
        public async Task<bool> Exists(int usuarioId, int rolId)
        {
            return await _context.RolesUsuarios
                .AnyAsync(ru => ru.UsuarioId == usuarioId && ru.RolId == rolId);
        }

        public async Task SaveAsyncChanges()
        {
            await _context.SaveChangesAsync();
        }
    }
}