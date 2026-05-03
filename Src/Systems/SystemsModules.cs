using WepAPI.Src.Usuarios;
using WepAPI.Src.Wep;

namespace WepAPI.Src.Systems;

/// <summary>
/// Clase encargada de encapsular todos los modulos del sistema para importarlos en Program.cs
/// </summary> 

public static class SystemsModules
{
    public static IServiceCollection AddAppModules(
        this IServiceCollection services,
        IConfiguration config
    )
    {
        services
            .AddWEPModules(config) //Todos los servicios del sistema wep
            .AddUsuariosModule(config); //Todos los servicios del sistema de usaurios
        return services;
    }
}