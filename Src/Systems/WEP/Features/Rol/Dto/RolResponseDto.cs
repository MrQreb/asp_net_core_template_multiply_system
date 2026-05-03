using WepAPI.Src.Wep.Features.Rol.Entities;

namespace WepAPI.Src.Wep.Features.Rol.Dto
{
    public class RolResponseDto
    {
        public int Id { get; set; }
        public required string Nombre { get; set; }
        public required string Descripcion { get; set; }
        public bool EstaEliminado { get; set; }
        public DateTime FechaCreacion { get; set; }

        /// <summary>
        /// Metodo para mapear los atributos del rol
        /// </summary>
        /// <param name="rolEntity">Entidad del rol</param>
        /// <returns>RolResponseDto</returns>
        public static RolResponseDto FromEntity(RolEntity rolEntity) => new RolResponseDto
        {
            Id = rolEntity.Id,
            Nombre = rolEntity.Nombre,
            Descripcion = rolEntity.Descripcion ?? string.Empty,
            EstaEliminado = rolEntity.EstaEliminado,
            FechaCreacion = rolEntity.FechaCreacion
        };

    }
}