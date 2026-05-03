
using WepAPI.Src.Shared.Files.Helper;
using WepAPI.Src.Shared.Result;
using WepAPI.Src.Systems.Usuarios.Interfaces;
using WepAPI.Src.Systems.Usuarios.Modules.Usuario.Entities;
using WepAPI.Src.Systems.Usuarios.Repositories;
using WepAPI.Src.Usuarios.Features.Users.Dtos;
using WepAPI.Src.WEP.Modules.Users.Dtos;

namespace WepAPI.Src.Systems.Usuarios.Services
{
    /// <summary>   
    /// Contiene la lógica de negocio para la gestión de usuarios.
    /// Implementa operaciones CRUD usando el repositorio.
    /// </summary>
    public class UsuarioCrudService
    {
        private readonly IUsuarioCrudRepository _repo;
        private readonly ICrudRepositoryPlanta _repoPlanta;

        /// <summary>
        /// Inicializa el servicio de usuarios.
        /// </summary>
        /// <param name="repo">Repositorio de usuarios.</param>
        public UsuarioCrudService(
            IUsuarioCrudRepository repo,
            ICrudRepositoryPlanta repoPlanta
        )
        {
            _repo = repo;
            _repoPlanta = repoPlanta;
        }

        private async Task<string?> SaveImage(IHasImage dto)
        {
            if (dto.Imagen is null) return null;

            string? imageUrl = await FileHelper.Builder()
               .WithFile(dto.Imagen!)
               .WithDestination("wwwroot/images/users")
               .WithAllowedExtensions(AllowedFileTypes.Images)
               .WithMaxSize(2 * 1024 * 1024)
               .SaveAsync();

            return imageUrl;
        }
        public async Task<Result<UsuarioResponseDto>> Create(CreateUsuarioDto dto)
        {
            var planta = await _repoPlanta.CheckIfExistById(dto.PlantaId);

            if (!planta)
                return Result<UsuarioResponseDto>.NotFound("Planta no encontrada");

            var usuarioExistente = await _repo.CheckIfExistByUsuario(dto.Usuario);

            if (usuarioExistente)
                return Result<UsuarioResponseDto>.Conflict("El usuario ya está registrado");

            var urlImagen = await SaveImage(dto);

            var entity = new UsuarioEntity
            {
                NombreCompleto = dto.NombreCompleto,
                Correo = dto.Correo,
                Contrasena = dto.Contrasena,
                Usuario = dto.Usuario,
                Turno = dto.Turno,
                FechaCreacion = DateTime.Now,
                PlantaId = dto.PlantaId,
                UrlImagen = urlImagen ?? string.Empty
            };

            await _repo.Create(entity);
            await _repo.SaveAsyncChanges();

            return Result<UsuarioResponseDto>.Created(UsuarioResponseDto.FromEntity(entity));
        }

        public async Task<Result<UsuarioResponseDto>> GetByIdAsync(int id)
        {
            var user = await _repo.GetByIdAsync(id);

            if (user is null || !user.EstaActivo)
                return Result<UsuarioResponseDto>.NotFound($"Usuario {id} no encontrado");

            return Result<UsuarioResponseDto>.Success(UsuarioResponseDto.FromEntity(user));
        }

        public async Task<Result<UsuarioResponseDto>> Update(int id, UpdateUsuarioDto dto)
        {
            var entity = await _repo.GetByIdAsync(id);
            string urlImagen = "";

            if (entity is null || !entity.EstaActivo)
                return Result<UsuarioResponseDto>.NotFound($"Usuario {id} no encontrado");

            var planta = await _repoPlanta.CheckIfExistById(dto.PlantaId);

            if (!planta)
                return Result<UsuarioResponseDto>.NotFound("Planta no encontrada");

            if (dto.Imagen is not null)
            {
                urlImagen = await SaveImage(dto);
            }

            if (dto.NombreCompleto is not null) entity.NombreCompleto = dto.NombreCompleto;
            if (dto.Correo is not null) entity.Correo = dto.Correo;
            if (dto.Contrasena is not null) entity.Contrasena = dto.Contrasena;
            if (dto.Usuario is not null) entity.Usuario = dto.Usuario;
            if (dto.Turno.HasValue) entity.Turno = dto.Turno.Value;

            entity.FechaModificacion = DateTime.UtcNow;

            await _repo.Update(entity);
            await _repo.SaveAsyncChanges();

            return Result<UsuarioResponseDto>.Success(UsuarioResponseDto.FromEntity(entity));
        }

        public async Task<Result<bool>> Delete(int id)
        {
            var entity = await _repo.GetByIdAsync(id);

            if (entity is null || !entity.EstaActivo)
                return Result<bool>.NotFound($"Usuario {id} no encontrado");

            entity.FechaModificacion = DateTime.UtcNow;

            await _repo.Delete(entity);
            await _repo.SaveAsyncChanges();

            return Result<bool>.Success(true);
        }

        public async Task<Result<bool>> Disabled(int id)
        {
            var entity = await _repo.GetByIdAsync(id);

            if (entity is null)
                return Result<bool>.NotFound($"Usuario {id} no encontrado");

            entity.FechaModificacion = DateTime.UtcNow;

            await _repo.Disabled(entity);
            await _repo.SaveAsyncChanges();

            return Result<bool>.Success(true);
        }

        public async Task<Result<bool>> Enable(int id)
        {
            var entity = await _repo.GetByIdAsync(id);

            if (entity is null)
                return Result<bool>.NotFound($"Usuario {id} no encontrado");

            entity.FechaModificacion = DateTime.UtcNow;

            await _repo.Enable(entity);
            await _repo.SaveAsyncChanges();

            return Result<bool>.Success(true);
        }

    }
}