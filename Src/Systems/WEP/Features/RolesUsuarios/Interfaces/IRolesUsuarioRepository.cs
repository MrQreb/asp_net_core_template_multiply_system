

using WepAPI.Src.Wep.Features.RolesUsuarios.Entities;

namespace WepAPI.Src.Wep.Features.RolesUsuarioss.Interfaces
{
    /// <summary>
    /// Reglas para el repositorio del crud del RolesUsuarios
    /// </summary>
    public interface IRolesUsuarioRepository
    {
        Task<List<RolesUsuariosEntity>> GetRolesByUsuarioId(int usuarioId);
        Task<RolesUsuariosEntity> AddRoleToUsuario(int usuarioId, int rolId);
        Task RemoveRoleFromUsuario(int usuarioId, int rolId);
        Task<bool> Exists(int usuarioId, int rolId);
        Task SaveAsyncChanges();
    }
}