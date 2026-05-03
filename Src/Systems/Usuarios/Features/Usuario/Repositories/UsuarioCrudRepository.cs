using Microsoft.EntityFrameworkCore;
using WepAPI.Src.Systems.Usuarios.Modules.Usuario.Entities;
using WepAPI.Src.Systems.Usuarios.Repositories;
using WepAPI.Src.Usuarios.Infrastructure.Database;

namespace WepAPI.Src.WEP.Modules.Usuario.Repositories
{
    public class UsuarioCrudRepository : IUsuarioCrudRepository
    {
        private readonly UsuariosDbContext _db;

        public UsuarioCrudRepository(UsuariosDbContext db) => _db = db;

        public async Task<List<UsuarioEntity>> GetAllAsync()
        {
            return await _db.Usuarios
                .Where(u => u.EstaActivo)
                .Include(u => u.Planta)
                .ToListAsync();
        }

        public async Task<UsuarioEntity?> GetByIdAsync(int id)
        {
            return await _db.Usuarios
            .Include(u => u.Planta)
            .FirstOrDefaultAsync(u => u.Id == id);
        }

        public async Task<UsuarioEntity> Create(UsuarioEntity user)
        {
            var result = await _db.Usuarios.AddAsync(user);
            return result.Entity;
        }

        public Task Update(UsuarioEntity entity)
        {
            _db.Usuarios.Update(entity);
            return Task.CompletedTask;
        }

        public Task Delete(UsuarioEntity entity)
        {
            entity.EstaEliminado = true;
            return Task.CompletedTask;
        }


        public async Task<bool> CheckIfExistById(int id)
        {
            return await _db.Usuarios
                .AnyAsync(u => u.Id == id && u.EstaActivo);
        }

        public async Task<bool> CheckIfExistByUsuario(string usuario)
        {
            var usuarioEntity = await _db.Usuarios.FirstOrDefaultAsync(u => u.Usuario == usuario);

            if (usuarioEntity is not null) return true;
            return false;
        }

        public async Task SaveAsyncChanges()
        {
            await _db.SaveChangesAsync();
        }

        public Task Disabled(UsuarioEntity entity)
        {
            entity.EstaActivo = false;
            return Task.CompletedTask;
        }

        public Task Enable(UsuarioEntity entity)
        {
            entity.EstaActivo = true;
            return Task.CompletedTask;
        }
    }
}