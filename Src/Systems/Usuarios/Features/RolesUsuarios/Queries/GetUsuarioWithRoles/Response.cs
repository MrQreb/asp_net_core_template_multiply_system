namespace WepAPI.Src.Usuarios.Features.RolesUsuarios.Queries
{
    public class GetUsuarioWithRolesResponse
    {
        public int Id { get; set; }
        public required string Usuario { get; set; }
        public required string Nombre { get; set; }
        public required string Planta { get; set; }
        public required string UrlImagen { get; set; }
        public List<RolDto> Roles { get; set; } = new();
    }

    public class RolDto
    {
        public required int Id {get; set; }
        public required string Nombre { get; set;}
        public string? Descripcion { get; set;}
    }
}