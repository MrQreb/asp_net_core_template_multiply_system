

using WepAPI.Src.Systems.Usuarios.Repositories;
using WepAPI.Src.Systems.Usuarios.Services;
using WepAPI.Src.WEP.Modules.Usuario.Repositories;

namespace WepAPI.Src.Usuarios;
/// <summary>
/// Modulo que registra todos los servicios del modulo usuario de Sistema Usuarios.
/// </summary>
public static class UsuarioModules
{
    public static IServiceCollection AddUsuarioModules(
        this IServiceCollection services
    )
    {
        services.AddScoped<IUsuarioCrudRepository, UsuarioCrudRepository>();
        services.AddScoped<UsuarioCrudService>();
        services.AddScoped<IUsuarioFiltersRepository, UsuarioFiltersRepository>();
        services.AddScoped<UsersFilterService>();
        return services;
    }
}