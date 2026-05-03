namespace WepAPI.Src.Config
{
    /// <summary>
    /// Proporciona métodos de extensión para configurar CORS en la aplicación.
    /// </summary>
    public static class CorsConfig
    {
        /// <summary>
        /// Nombre de la política de CORS.
        /// </summary>
        public const string PolicyName = "CorsPolicy";

        /// <summary>
        /// Registra la configuración de CORS en el contenedor de servicios.
        /// </summary>
        /// <param name="services">Colección de servicios.</param>
        /// <param name="configuration">Configuración de la aplicación.</param>
        /// <returns>La colección de servicios para encadenamiento.</returns>
        public static IServiceCollection AddCorsConfig(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            var allowedOrigins = configuration["AllowedOrigins"]
                ?.Split(',', StringSplitOptions.RemoveEmptyEntries)
                ?? Array.Empty<string>();

            services.AddCors(options =>
            {
                options.AddPolicy(PolicyName, policy =>
                {
                    policy.WithOrigins(allowedOrigins)
                          .AllowAnyHeader()
                          .AllowAnyMethod()
                          .AllowCredentials();
                });
            });

            return services; 
        }
    }
}