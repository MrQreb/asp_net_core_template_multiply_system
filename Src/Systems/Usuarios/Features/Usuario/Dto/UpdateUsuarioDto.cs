
using WepAPI.Src.Systems.Usuarios.Interfaces;

namespace WepAPI.Src.Usuarios.Features.Users.Dtos;
public class UpdateUsuarioDto:IHasImage
{
    public string? NombreCompleto { get; set; }
    public string? Usuario { get; set; }
    public string? Contrasena { get; set; }
    public string? Correo { get; set; }
    public int? Turno { get; set; }
    public IFormFile? Imagen {get; set;}

    public bool? EstaActivo { get; set; }
    public bool? EstaEliminado { get; set; }
    public DateTime? FechaModificacion { get; set; }
    public int PlantaId { get; set; }

}