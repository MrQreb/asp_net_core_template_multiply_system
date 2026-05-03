using Microsoft.EntityFrameworkCore;
using WepAPI.Src.Usuarios.Features.Rol.Entities;
using WepAPI.Src.Usuarios.Features.Rol.Interfaces;
using WepAPI.Src.Usuarios.Infrastructure.Database;
namespace WepAPI.Src.Usuarios.Features.Repositories
{
    public class RolCrudRepository : IRolCrudRepository
    {
        private readonly UsuariosDbContext _db;

        public RolCrudRepository(UsuariosDbContext db) => _db = db;

        public async Task<bool> CheckIfExistById(int id)
        {
            return await _db.Roles.
            AnyAsync(u => u.Id == id && !u.EstaEliminado);
        }

        public async Task<RolEntity> Create(RolEntity entity)
        {
            var result = await _db.Roles.AddAsync(entity);
            return result.Entity;
        }

        public Task Delete(RolEntity entity)
        {
            entity.EstaEliminado = true;
            _db.Update(entity);
            return Task.CompletedTask;
        }

        public async Task<List<RolEntity>> GetAllAsync()
        {
             return await _db.Roles
             .Where( u => !u.EstaEliminado )
             .ToListAsync();
        }

        public async Task<RolEntity?> GetByIdAsync(int id)
        {
            return await _db.Roles
            .FirstOrDefaultAsync( u => u.Id == id);
        }

        public async Task SaveAsyncChanges()
        {
            await _db.SaveChangesAsync();
        }

        public Task Update(RolEntity entity)
        {
            _db.Roles.Update(entity);
            return Task.CompletedTask;
        }
    }
}