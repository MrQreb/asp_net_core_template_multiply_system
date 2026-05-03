using Microsoft.EntityFrameworkCore;
namespace WepAPI.Src.Wep.Infrastructure.Database;
/// <summary>
/// Configuración de la base de datos y su registro en el contenedor de servicios.
/// </summary>
public static class DatabaseWepModule
{
    /// <summary>
    /// Agrega el contexto de base de datos usando SQL Server.
    /// </summary>
    /// <param name="services">Colección de servicios de la aplicación.</param>
    /// <param name="configuration">Configuración para obtener la cadena de conexión.</param>
    /// <returns>La colección de servicios actualizada.</returns>
    public static IServiceCollection AddDatabaseWep(
        this IServiceCollection services,
        IConfiguration configuration
    )
    {
        services.AddDbContext<WepDbContext>(options =>
            options.UseSqlServer(
                configuration.GetConnectionString("WepConnection"),
                sqlOptions =>
                {
                    sqlOptions.EnableRetryOnFailure(
                        maxRetryCount: 3,
                        maxRetryDelay: TimeSpan.FromSeconds(10),
                        errorNumbersToAdd: null
                    );
                }));
        return services;
    }
}