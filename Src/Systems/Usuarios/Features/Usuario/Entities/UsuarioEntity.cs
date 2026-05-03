using WepAPI.Src.Systems.Usuarios.Modules.Planta.Entities;
using WepAPI.Src.Usuarios.Features.RolesUsuarios.Entities;
namespace WepAPI.Src.Systems.Usuarios.Modules.Usuario.Entities;

public class UsuarioEntity
{
    public int Id { get; set; }
    public required string NombreCompleto { get; set; }
    public required string Usuario { get; set; }
    public required string Contrasena { get; set; }
    public string? Correo { get; set; }
    public required int Turno { get; set; }
    public string? UrlImagen { get; set; }
    public bool EstaActivo { get; set; } = true;
    public bool EstaEliminado { get; set; } = false;
    public DateTime FechaCreacion { get; set; }
    public DateTime? FechaModificacion { get; set; }

    //FK planta
    public int PlantaId { get; set; }

    //Navegacion
    public PlantaEntity? Planta { get; set; }

    public ICollection<RolesUsuariosEntity> RolesUsuarios { get; set; } = new List<RolesUsuariosEntity>();

}