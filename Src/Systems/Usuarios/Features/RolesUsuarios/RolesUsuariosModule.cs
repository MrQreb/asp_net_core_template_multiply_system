
using WepAPI.Src.Usuarios.Features.Repositories;
using WepAPI.Src.Usuarios.Features.Rol.Interfaces;
using WepAPI.Src.Usuarios.Features.Rol.Services;
using WepAPI.Src.Usuarios.Features.RolesUsuarios.Queries;
namespace WepAPI.Src.Usuarios;

/// <summary>
/// Modulo que registra todos los servicios de todos los modulos.
/// </summary>
public static class RolesUsuariosModule
{
    public static IServiceCollection AddRolesUsuariosModule(
        this IServiceCollection services
    )
    {
        // Repositories
        services.AddScoped<IRolesUsuarioRepository, RolesUsuarioRepository>();

        // Services 
        services.AddScoped<RolesUsuarioService>();

        // CQRS Handlers
        services.AddScoped<IQueryHandler<GetUsuarioWithRolesQuery, GetUsuarioWithRolesResponse>,GetUsuarioWithRolesHandler>();
        return services;
    }
}