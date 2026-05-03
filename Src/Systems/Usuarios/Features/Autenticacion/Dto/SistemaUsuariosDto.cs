using WepAPI.Src.Usuarios.Features.Rol.Dto;
using WepAPI.Src.WEP.Modules.Users.Dtos;

namespace WepAPI.Src.Usuarios.Features.Autenticacion
{
    public class SistemaUsuariosDto
    {
        public List<RolUsuarioDto> Roles { get; set; } = new();
        public string Token { get; set; } = string.Empty;
    }
}