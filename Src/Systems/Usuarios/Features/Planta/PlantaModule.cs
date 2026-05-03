

using WepAPI.Src.Systems.Usuarios.Modules.Planta.Services;
using WepAPI.Src.Systems.Usuarios.Repositories;
using WepAPI.Src.WEP.Modules.Planta.Repositories;

namespace WepAPI.Src.Usuarios;

/// <summary>
/// Modulo que registra todos los servicios de todos los modulos.
/// </summary>
public static class PlantaModule
{
    public static IServiceCollection AddPlantaModule(
        this IServiceCollection services
    )
    {
        services.AddScoped<ICrudRepositoryPlanta, PlantaCrudRepository>();
        services.AddScoped<PlantaCrudService>();
        return services;
    }
}