using WepAPI.Src.Config;
using WepAPI.Src.Config.WepAPI.Src.Config;
using WepAPI.Src.Systems;
namespace WepAPI;

public class Program
{
    public static async Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Services.AddControllers();

        //Configuracion del versionamiento de api
        builder.Services.AddVersioning();

        //Configuracion de la documentacion con open api
        builder.Services.AddOpenApiConfiguration();

        //Configuracion de poling rate
        builder.Services.AddRateLimitingConfig();

        //Configuracion de cors
        builder.Services.AddCorsConfig(builder.Configuration);

        //Leer los modulos
        builder.Services.AddAppModules(builder.Configuration);

        //Configuracion del jwt
        builder.Services.AddJwtConfiguration(builder.Configuration);


        // Logs de las bases de datos

        // await DatabaseInitializer.InitializeDbAsync<UsuariosDbContext>(
        //     app.Services,
        //     "UsuariosDB"
        // );

        var app = builder.Build();


        // Necesario para cors
        app.UseRouting();

        //Permite usar servir archivos estaticos
        app.UseStaticFiles();

        // Activa cors
        app.UseCors(CorsConfig.PolicyName);

        // Rate limit
        app.UseRateLimiter();

        // Swagger / herramientas
        app.UseOpenApiConfig();
        app.UseDevelopmentTools();

        // Seguridad

        //Seguridad
        app.UseAuthentication();
        app.UseAuthorization();
        // app.UseHttpsRedirection();
        // Endpoints
        app.MapControllers();
        //Configuracion de Quest PDF
        QuestPDFConfig.AddConfiguration();
        app.Run();
    }
}