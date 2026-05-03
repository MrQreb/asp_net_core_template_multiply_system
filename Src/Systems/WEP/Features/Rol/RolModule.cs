



using WepAPI.Src.Systems.Wep.Features.Rol.Services;
using WepAPI.Src.Wep.Features.Rol.Interfaces;
using WepAPI.Src.Wep.Features.Rol.Repositories;

namespace WepAPI.Src.Wep;

/// <summary>
/// Modulo que registra todos los servicios de todos los modulos.
/// </summary>
public static class RolModule
{
    public static IServiceCollection AddRolModule(
        this IServiceCollection services
    )
    {
        services.AddScoped<IRolCrudRepository, RolCrudRepository>();
        services.AddScoped<RolCrudService>();
        return services;
    }
}