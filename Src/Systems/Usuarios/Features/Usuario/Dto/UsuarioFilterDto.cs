namespace WepAPI.Src.Usuarios.Features.Users.Dtos;

/// <summary>
/// Parametros opcionales para filtrar usuarios.
/// </summary>
public class UsuarioFilterDto
{
    public string? Nombre { get; set; }
    public string? Correo { get; set; }
    public int? Turno { get; set; }
    public bool? EstaActivo { get; set; }
    public bool? EstaEliminado { get; set; } = false;
    public string? NombrePlanta { get; set; }
}
