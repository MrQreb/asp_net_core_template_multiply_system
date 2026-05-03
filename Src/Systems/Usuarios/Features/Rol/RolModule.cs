

using WepAPI.Src.Systems.Rol.Services;
using WepAPI.Src.Usuarios.Features.Repositories;
using WepAPI.Src.Usuarios.Features.Rol.Interfaces;

namespace WepAPI.Src.Usuarios;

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