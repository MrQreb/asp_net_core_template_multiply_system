using Microsoft.EntityFrameworkCore;
using WepAPI.Src.Systems.Usuarios.Modules.Planta.Entities;
using WepAPI.Src.Systems.Usuarios.Repositories;
using WepAPI.Src.Usuarios.Infrastructure.Database;

namespace WepAPI.Src.WEP.Modules.Planta.Repositories
{


    public class PlantaCrudRepository : ICrudRepositoryPlanta
    {

        private readonly UsuariosDbContext _db;

        public PlantaCrudRepository(UsuariosDbContext db) => _db = db;

        public async Task<bool> CheckIfExistById(int id)
        {
           return await _db.Plantas
           .AnyAsync( 
                u => u.Id == id
                 && !u.EstaEliminado
            );
        }

        public async Task<PlantaEntity> Create(PlantaEntity entity)
        {
            var result  =  await _db.AddAsync(entity);
            return result.Entity;
        }

        public Task Delete(PlantaEntity entity)
        {
            entity.EstaEliminado = true;
            _db.Plantas.Update(entity);
            return Task.CompletedTask;
        }

        public async Task<List<PlantaEntity>> GetAllAsync()
        {
            return await _db.Plantas
            .Where( u => !u.EstaEliminado)
            .ToListAsync();
        }

        public async Task<PlantaEntity?> GetByIdAsync(int id)
        {
            return await _db.Plantas.FindAsync(id);
        }

        public Task SaveAsyncChanges()
        {
            return _db.SaveChangesAsync();
        }

        public Task Update(PlantaEntity entity)
        {
            _db.Plantas.Update(entity);
            return Task.CompletedTask;
        }
    }
}