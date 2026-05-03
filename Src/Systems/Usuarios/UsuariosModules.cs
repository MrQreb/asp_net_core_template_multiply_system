using WepAPI.Src.Usuarios.Autenticacion;
using WepAPI.Src.Usuarios.Infrastructure.Database;
namespace WepAPI.Src.Usuarios;

/// <summary>
/// Modulo que registra todos los servicios de todos los modulos.
/// </summary>
public static class UsuariosModules
{
    public static IServiceCollection AddUsuariosModule(
        this IServiceCollection services,
        IConfiguration config   
    )
    {
        services.AddDatabaseUsuarios(config);
        
        services.AddUsuarioModules();
        services.AddPlantaModule();
        services.AddRolModule();
        services.AddRolesUsuariosModule();
        services.AddAutenticacionModule();
        return services;
    }
}