using WepAPI.Src.Systems.Usuarios.Modules.Usuario.Entities;

namespace WepAPI.Src.Systems.Usuarios.Modules.Planta.Entities;

public class PlantaEntity
{
    public int Id { get; set; }
    public required string Nombre { get; set; }
    public DateTime FechaCreacion { get; set; } = DateTime.Now;
    public bool EstaEliminado { get; set; } = false;

    public ICollection<UsuarioEntity>? Usuarios { get; set; }

}
