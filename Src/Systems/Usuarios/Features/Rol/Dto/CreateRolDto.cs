namespace WepAPI.Src.Usuarios.Features.Rol.Dto
{
    public class CreateRolDto
    {
        public required string Nombre { get; set; }
        public string? Descripcion { get; set; }
    }
}