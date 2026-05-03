
using WepAPI.Src.Wep.Features.Rol.Entities;

namespace WepAPI.Src.Wep.Features.RolesUsuarios.Entities
{
    /// <summary>
    /// Tabla intermedia. Incluye usuario y sus roles
    /// </summary> 
    public class RolesUsuariosEntity
    {
        public int UsuarioId { get; set; }
        public int RolId { get; set; }
        public RolEntity? Rol { get; set; }
    }
}