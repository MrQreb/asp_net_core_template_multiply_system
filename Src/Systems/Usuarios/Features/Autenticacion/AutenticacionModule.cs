using Microsoft.AspNetCore.Identity;
using WepAPI.Src.Usuarios.Features.Autenticacion.Interfaces;
using WepAPI.Src.Usuarios.Features.Autenticacion.Repositories;
using WepAPI.Src.Usuarios.Features.Autenticacion.Services;
using WepAPI.Src.Usuarios.Features.Rol.Services;
using WepAPI.Src.WEP.Modules.Users.Dtos;
namespace WepAPI.Src.Usuarios.Autenticacion;
public static class AutenticacionModule
{
    public static IServiceCollection AddAutenticacionModule(
        this IServiceCollection services
    )
    {
        services.AddScoped<IAutenticacionRepository, AutenticacionRepository>();
        services.AddScoped<AutenticacionService>();
        services.AddScoped<RolesUsuarioService>();
        services.AddScoped<JwtTokenService>();
        services.AddScoped<IPasswordHasher<UsuarioResponseDto>, PasswordHasher<UsuarioResponseDto>>(); 
        return services;
    }
}