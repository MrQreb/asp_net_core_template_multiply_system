using WepAPI.Src.Usuarios.Features.Rol.Dto;
using WepAPI.Src.Usuarios.Features.Rol.Interfaces;
using WepAPI.Src.Usuarios.Features.RolesUsuarios.Dto;
using WepAPI.Src.Usuarios.Features.RolesUsuarios.Entities;
namespace WepAPI.Src.Usuarios.Features.Rol.Services
{
    public class RolesUsuarioService
    {
        private readonly IRolesUsuarioRepository _repo;

        public RolesUsuarioService(IRolesUsuarioRepository repo)
        {
            _repo = repo;
        }

        public async Task<List<RolUsuarioDto>> GetRolesByUsuario(int usuarioId)
        {
            var roles = await _repo.GetRolesByUsuarioId(usuarioId);

            return roles.Select(r => new RolUsuarioDto
            {
                RolId = r.RolId,
                Nombre = r.Rol?.Nombre ?? string.Empty,
                Descripcion = r.Rol?.Descripcion
            }).ToList();
        }

        public async Task<RolesUsuariosEntity> AssignRole(int usuarioId, int rolId)
        {
            var exists = await _repo.Exists(usuarioId, rolId);

            if (exists)
                throw new Exception("El usuario ya tiene este rol");

            var entity = await _repo.AddRoleToUsuario(usuarioId, rolId);
            await _repo.SaveAsyncChanges();
            return entity;
        }
        public async Task<bool> RemoveRole(int usuarioId, int rolId)
        {
            await _repo.RemoveRoleFromUsuario(usuarioId, rolId);
            await _repo.SaveAsyncChanges();

            return true;
        }

        public async Task<bool> HasRole(int usuarioId, int rolId)
        {
            return await _repo.Exists(usuarioId, rolId);
        }

        public async Task RemoveAllRoles(int usuarioId)
        {
            var roles = await _repo.GetRolesByUsuarioId(usuarioId);

            foreach (var rol in roles)
            {
                await _repo.RemoveRoleFromUsuario(usuarioId, rol.RolId);
            }

            await _repo.SaveAsyncChanges();
        }
        /// <summary>
        /// Elimina los roles que no vegan en la lista de rolesId 
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        public async Task ReplaceRoles(CreateMultipliRolesUsuarioDto dto)
        {
            var existingRoles = await _repo.GetRolesByUsuarioId(dto.UsuarioId);

            var existingIds = existingRoles
                .Select(r => r.RolId)
                .ToHashSet();

            var newIds = dto.RolesId.ToHashSet();

            var rolesToRemove = existingIds.Except(newIds).ToList();

            var rolesToAdd = newIds.Except(existingIds).ToList();

            if (rolesToRemove.Any())
            {
                foreach (var rolId in rolesToRemove)
                {
                    await _repo.RemoveRoleFromUsuario(dto.UsuarioId, rolId);
                }
            }

            if (rolesToAdd.Any())
            {
                await _repo.AddRolesToUsuario(dto.UsuarioId, rolesToAdd);
            }

            await _repo.SaveAsyncChanges();
        }
    }
}