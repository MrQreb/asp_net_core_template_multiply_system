using Microsoft.EntityFrameworkCore;
using WepAPI.Src.Wep.Features.Rol.Entities;
using WepAPI.Src.Wep.Features.Rol.Interfaces;
using WepAPI.Src.Wep.Infrastructure.Database;
namespace WepAPI.Src.Wep.Features.Rol.Repositories
{
    public class RolCrudRepository : IRolCrudRepository
    {
        private readonly WepDbContext _db;

        public RolCrudRepository(WepDbContext db) => _db = db;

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