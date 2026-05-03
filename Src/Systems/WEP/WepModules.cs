using WepAPI.Src.Wep.Infrastructure.Database;

namespace WepAPI.Src.Wep;

/// <summary>
/// Modulo que registra todos los servicios de todos los modulos.
/// </summary>
public static class WEPModules
{
    public static IServiceCollection AddWEPModules(
        this IServiceCollection services,
        IConfiguration config

    )
    {
        services
            .AddRolModule()
            .AddRolesUsuariosModule()
            .AddDatabaseWep(config);
            // .AddUnitOfWork();
        return services;
    }
}