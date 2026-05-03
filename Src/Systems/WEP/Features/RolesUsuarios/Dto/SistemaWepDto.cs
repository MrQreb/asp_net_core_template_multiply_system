using WepAPI.Src.Wep.Features.Rol.Dto;

namespace WepAPI.Src.Wep.Features.RolesUsuarios
{
    public class SistemaWepDto
    {
        public List<RolUsuarioDto> Roles { get; set; } = new();
        public string Token { get; set; } = string.Empty;
    }

}