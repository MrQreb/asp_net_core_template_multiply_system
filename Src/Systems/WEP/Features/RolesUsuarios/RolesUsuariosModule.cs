

using WepAPI.Src.Wep.Features.Rol.Repositories;
using WepAPI.Src.Wep.Features.Rol.Services;
using WepAPI.Src.Wep.Features.RolesUsuarioss.Interfaces;
using WepAPI.Src.WEP.Modules.Usuario.Repositories;

namespace WepAPI.Src.Wep;

/// <summary>
/// Modulo que registra todos los servicios de todos los modulos.
/// </summary>
public static class RolesUsuariosModule
{
    public static IServiceCollection AddRolesUsuariosModule(
        this IServiceCollection services
    )
    {
        services.AddScoped<IRolesUsuarioRepository, RolesUsuarioRepository>();
        services.AddScoped<RolesUsuarioService>();
        services.AddScoped<UsuarioCrudRepository>();
        return services;
    }
}