using Microsoft.EntityFrameworkCore;

namespace WepAPI.Src.Config;

public static class DatabaseInitializer
{
    public static async Task InitializeDbAsync<TContext>(
        IServiceProvider services,
        string dbName
    ) where TContext : DbContext
    {
        using var scope = services.CreateScope();

        var logger = scope.ServiceProvider
            .GetRequiredService<ILoggerFactory>()
            .CreateLogger($"Database:{dbName}");

        try
        {
            var context = scope.ServiceProvider.GetRequiredService<TContext>();

            var connection = context.Database.GetDbConnection();

            logger.LogInformation($"Inicializando DB: {dbName}");
            logger.LogInformation($"Server: {connection.DataSource}");
            logger.LogInformation($"Database: {connection.Database}");

            if (await context.Database.CanConnectAsync())
            {
                logger.LogInformation($"Conexión con base de datos:{dbName}");
            }
            else
            {
                logger.LogWarning($"No se pudo conectar con la base de datos: {dbName}");
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex, $"Error inicializando con: {dbName}");
        }
    }
}