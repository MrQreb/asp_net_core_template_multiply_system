using WepAPI.Src.Usuarios.Features.RolesUsuarios.Entities;

namespace WepAPI.Src.Usuarios.Features.Rol.Entities
{
    public class RolEntity
    {
        public int Id { get; set; }
        public required string Nombre { get; set; }
        public string? Descripcion { get; set; }
        public bool EstaEliminado { get; set; }
        public DateTime FechaCreacion { get; set; } = DateTime.Now;
        public ICollection<RolesUsuariosEntity> RolesUsuarios { get; set; } = new List<RolesUsuariosEntity>();
    }
}