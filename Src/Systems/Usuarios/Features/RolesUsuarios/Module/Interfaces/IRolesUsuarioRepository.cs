
using WepAPI.Src.Usuarios.Features.RolesUsuarios.Entities;
namespace WepAPI.Src.Usuarios.Features.Rol.Interfaces
{
    /// <summary>
    /// Reglas para el repositorio del crud del RolesUsuarios
    /// </summary>
    public interface IRolesUsuarioRepository
    {
        Task<List<RolesUsuariosEntity>> GetRolesByUsuarioId(int usuarioId);
        Task<RolesUsuariosEntity> AddRoleToUsuario(int usuarioId, int rolId);
        Task AddRolesToUsuario(int usuarioId, List<int> rolesIds);
        Task RemoveRoleFromUsuario(int usuarioId, int rolId);
        Task<bool> Exists(int usuarioId, int rolId);
        Task SaveAsyncChanges();

    }
}