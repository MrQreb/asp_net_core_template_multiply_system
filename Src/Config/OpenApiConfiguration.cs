using Microsoft.OpenApi;

namespace WepAPI.Src.Config
{
    public static class OpenApiConfiguration
    {   
        //Configuracion de docuemtnos
        public static IServiceCollection AddOpenApiConfiguration(this IServiceCollection services)
        {
            RegisterDocument(services, "app-tags-v1", "App Tags API V1", "app-tags-v1");
            RegisterDocument(services, "wep-v1", "WEP API V1", "wep-v1");
            RegisterDocument(services, "usuarios-v1", "Usuarios api V1", "usuarios-v1");
            RegisterDocument(services, "wep-v2", "WEP API V2", "wep-v2");

            return services;
        }

        private static void RegisterDocument(
            IServiceCollection services,
            string documentName,
            string title,
            string version
        )
        {
            services.AddOpenApi(documentName, options =>
            {
                options.AddDocumentTransformer((doc, ctx, ct) =>
                {
                    doc.Info = new OpenApiInfo
                    {
                        Title = title,
                        Version = version
                    };

                    AddJwtBearerSecurity(doc);

                    return Task.CompletedTask;
                });
            });
        }


        /// <summary>
        /// Configuracion global para poner JWT 
        /// </summary>
        /// <param name="doc"></param>
        private static void AddJwtBearerSecurity(OpenApiDocument doc)
        {
            doc.Components ??= new OpenApiComponents();
            doc.Components.SecuritySchemes ??= new Dictionary<string, IOpenApiSecurityScheme>();

            doc.Components.SecuritySchemes["Bearer"] = new OpenApiSecurityScheme
            {
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT",
                In = ParameterLocation.Header,
                Description = "Ingresa el token como: Bearer {token}"
            };

            // En OpenAPI.NET 3.x la propiedad es Security (no SecurityRequirements)
            doc.Security ??= new List<OpenApiSecurityRequirement>();

            doc.Security.Add(new OpenApiSecurityRequirement
            {
                [new OpenApiSecuritySchemeReference("Bearer", doc, null)] = new List<string>()
            });
        }

        public static WebApplication UseOpenApiConfig(this WebApplication app)
        {
            app.MapOpenApi("/openapi/{documentName}.json");
            return app;
        }
    }
}