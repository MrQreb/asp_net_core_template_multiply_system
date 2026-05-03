namespace WepAPI.Src.Usuarios.Features.RolesUsuarios.Dto
{
    public class CreateMultipliRolesUsuarioDto
    {
       public int UsuarioId { get; set; }
       public required List<int> RolesId { get; set; }
    }
}