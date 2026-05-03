using Microsoft.EntityFrameworkCore;

namespace WepAPI.Src.Usuarios.Infrastructure.Database;

/// <summary>
/// Configuración de PostgreSQL y registro del contexto.
/// </summary>
public static class DatabaseUsuariosModule
{
    public static IServiceCollection AddDatabaseUsuarios(
        this IServiceCollection services,
        IConfiguration configuration
    )
    {
        services.AddDbContext<UsuariosDbContext>(options =>
            options.UseNpgsql(
                configuration.GetConnectionString("PostgresConnection"),
                npgsqlOptions =>
                {
                    npgsqlOptions.EnableRetryOnFailure(
                        maxRetryCount: 3,
                        maxRetryDelay: TimeSpan.FromSeconds(10),
                        errorCodesToAdd: null
                    );
                }));

        return services;
    }
}