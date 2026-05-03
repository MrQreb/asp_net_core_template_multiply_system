namespace WepAPI.Src.Usuarios.Features.Autenticacion
{
    public class LoginDto
    {
        public required string Usuario { get; set; }
        public required string Contrasena { get; set; }
    }
}