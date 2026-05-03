using WepAPI.Src.Systems.Usuarios.Modules.Usuario.Entities;
using WepAPI.Src.Usuarios.Features.Rol.Entities;

namespace WepAPI.Src.Usuarios.Features.RolesUsuarios.Entities
{
    /// <summary>
    /// Tabla intermedia. Incluye usuario y sus roles
    /// </summary> 
    public class RolesUsuariosEntity
    {
        public int UsuarioId { get; set; }
        public int RolId { get; set; }
        public UsuarioEntity? Usuario { get; set; }
        public RolEntity? Rol { get; set; }

    }
}