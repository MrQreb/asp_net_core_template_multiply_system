using WepAPI.Src.Systems.Usuarios.Modules.Planta.Entities;

namespace WepAPI.Src.Systems.Usuarios.Features.Planta.Dtos;

public class PlantaReponseDto
{
   public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public DateTime FechaCreacion { get; set; }

    // Metodo para mapeo
    public static PlantaReponseDto FromEntity(PlantaEntity plantaEntity) => new()
    {
        Id = plantaEntity.Id,
        Nombre = plantaEntity.Nombre,
        FechaCreacion = plantaEntity.FechaCreacion,
    };
}