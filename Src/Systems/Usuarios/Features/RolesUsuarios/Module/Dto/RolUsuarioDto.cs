namespace WepAPI.Src.Usuarios.Features.Rol.Dto
{
    public class RolUsuarioDto
    {
        public int RolId { get; set; }
        public required string Nombre { get; set; }
        public  string? Descripcion  { get; set; }
    }
}