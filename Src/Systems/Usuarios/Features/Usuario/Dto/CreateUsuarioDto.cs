using System.ComponentModel.DataAnnotations;
using WepAPI.Src.Systems.Usuarios.Interfaces;

namespace WepAPI.Src.Usuarios.Features.Users.Dtos;

public class CreateUsuarioDto:IHasImage
{
    [Required]
    public required string NombreCompleto { get; set; }
    [Required]
    public required string Usuario { get; set; }
    [Required]
    public required string Contrasena { get; set; }
    public string? Correo { get; set; }

    [Required]
    public required int Turno { get; set; }

    public IFormFile? Imagen { get; set; }

    [Required]
    public required int PlantaId { get; set; }

}