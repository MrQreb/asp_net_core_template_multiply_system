using WepAPI.Src.Systems.Usuarios.Modules.Usuario.Entities;

namespace WepAPI.Src.WEP.Modules.Users.Dtos;

public class UsuarioResponseDto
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
    public string? Planta { get; set; }
    public int? PlantaId { get; set; }

    // Metodo para mapeo

    public static UsuarioResponseDto FromEntity(UsuarioEntity usuarioEntity) => new()
    {
        Id = usuarioEntity.Id,
        NombreCompleto = usuarioEntity.NombreCompleto,
        Usuario = usuarioEntity.Usuario,
        Contrasena = usuarioEntity.Contrasena,
        Correo = usuarioEntity.Correo,
        Turno = usuarioEntity.Turno,
        UrlImagen = usuarioEntity.UrlImagen,
        EstaActivo = usuarioEntity.EstaActivo,
        EstaEliminado = usuarioEntity.EstaEliminado,
        FechaCreacion = usuarioEntity.FechaCreacion,
        FechaModificacion = usuarioEntity.FechaModificacion,

        Planta = usuarioEntity.Planta?.Nombre,
        PlantaId = usuarioEntity.PlantaId


    };
}