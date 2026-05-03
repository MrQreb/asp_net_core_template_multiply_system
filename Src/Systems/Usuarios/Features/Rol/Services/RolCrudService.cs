
using WepAPI.Src.Usuarios.Features.Rol.Dto;
using WepAPI.Src.Usuarios.Features.Rol.Entities;
using WepAPI.Src.Usuarios.Features.Rol.Interfaces;
namespace WepAPI.Src.Systems.Rol.Services
{
    /// <summary>   
    /// Contiene la lógica de negocio para la gestión de Roles.
    /// Implementa operaciones CRUD usando el repositorio.
    /// </summary>
    public class RolCrudService
    {
        private readonly IRolCrudRepository _repo;

        /// <summary>
        /// Inicializa el servicio de usuarios.
        /// </summary>
        /// <param name="repo">Repositorio de usuarios.</param>
        public RolCrudService(
            IRolCrudRepository repo
        )
        {
            _repo = repo;
        }

        public async Task<List<RolResponseDto>> GetAllAsync()
        {
            var roles = await _repo.GetAllAsync();

            return roles
                .Select(RolResponseDto.FromEntity)
                .ToList();
        }

        public async Task<RolResponseDto> Create(CreateRolDto dto)
        {
            var rolEntity = new RolEntity
            {
                Nombre = dto.Nombre
            };

            if (dto.Descripcion is not null) rolEntity.Descripcion = dto.Descripcion;
            await _repo.Create(rolEntity);
            await _repo.SaveAsyncChanges();
            return RolResponseDto.FromEntity(rolEntity);
        }

        public async Task<RolResponseDto?> GetByIdAsync(int id)
        {
            var rolEntity = await _repo.GetByIdAsync(id);
            if (rolEntity is null || !rolEntity.EstaEliminado) return null;
            return RolResponseDto.FromEntity(rolEntity);
        }

        public async Task<RolResponseDto?> Update(int id, UpdateRolDto dto)
        {
            var rolEntity = await _repo.GetByIdAsync(id);

            if (rolEntity is null) return null;

            if (dto.Descripcion is not null) rolEntity.Descripcion = dto.Descripcion;
            if (dto.Nombre is not null) rolEntity.Nombre = dto.Nombre;
            await _repo.Update(rolEntity);
            await _repo.SaveAsyncChanges();
            return RolResponseDto.FromEntity(rolEntity);
        }


        public async Task<bool> Delete(int id)
        {
            var rolEntity = await _repo.GetByIdAsync(id);

            if (rolEntity is null || rolEntity.EstaEliminado) return false;

            rolEntity.EstaEliminado = false;
            await _repo.Delete(rolEntity);
            await _repo.SaveAsyncChanges();
            return true;
        }
    }
}