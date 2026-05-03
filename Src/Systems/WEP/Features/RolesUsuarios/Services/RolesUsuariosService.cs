using WepAPI.Src.Shared.Result;
using WepAPI.Src.Wep.Features.Rol.Dto;
using WepAPI.Src.Wep.Features.RolesUsuarios.Entities;
using WepAPI.Src.Wep.Features.RolesUsuarioss.Interfaces;
using WepAPI.Src.WEP.Modules.Usuario.Repositories;

namespace WepAPI.Src.Wep.Features.Rol.Services
{
    public class RolesUsuarioService
    {
        private readonly IRolesUsuarioRepository _repo;
        private readonly UsuarioCrudRepository _usuarioRepo;

        public RolesUsuarioService(
            IRolesUsuarioRepository repo,
            UsuarioCrudRepository usuarioRepo
        )
        {
            _repo = repo;
            _usuarioRepo = usuarioRepo;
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

        public async Task<Result<RolesUsuariosEntity>> AssignRole(int usuarioId, int rolId)
        {

            var usuario = await _usuarioRepo.GetByIdAsync(usuarioId);

            if (usuario is null) return Result<RolesUsuariosEntity>.NotFound($"No existe el usuario con id: {usuarioId}");

            var entity = await _repo.AddRoleToUsuario(usuarioId, rolId);

            await _repo.SaveAsyncChanges();

            return Result<RolesUsuariosEntity>.Success(entity);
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

        public async Task<Result<bool>> AssignRoles(int usuarioId, List<int> rolesIds)
        {
            var usuario = await _usuarioRepo.GetByIdAsync(usuarioId);
            if (usuario is null) return Result<bool>.NotFound($"No existe el usuario con id: {usuarioId}");


            foreach (var rolId in rolesIds)
            {
                if (!await _repo.Exists(usuarioId, rolId))
                {
                    await _repo.AddRoleToUsuario(usuarioId, rolId);
                }
            }
            
            await _repo.SaveAsyncChanges();
            return Result<bool>.Success(true);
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
    }
}