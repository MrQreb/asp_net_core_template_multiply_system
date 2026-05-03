using WepAPI.Src.Wep.Features.RolesUsuarios;
using WepAPI.Src.WEP.Modules.Users.Dtos;

namespace WepAPI.Src.Usuarios.Features.Autenticacion
{
    public class AuthResponseDto
    {
        public required UsuarioResponseDto Usuario { get; set; }
        public required SistemaUsuariosDto SistemaUsuariosDto { get; set; }
        public required SistemaWepDto SistemaWepDto { get; set; }
    }
}