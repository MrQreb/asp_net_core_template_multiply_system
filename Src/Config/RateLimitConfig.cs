using Microsoft.AspNetCore.RateLimiting;
using System.Text.Json;
using System.Threading.RateLimiting;

namespace WepAPI.Src.Config
{
    /// <summary>
    /// Configuración global de limitación de peticiones (rate limiting).
    /// Controla cuántas requests puede hacer un cliente en un periodo de tiempo.
    /// </summary>
    public static class RateLimitConfig
    {
        /// <summary>
        /// Nombre de la política de rate limiting.
        /// </summary>
        public const string PolicyName = "FixedPolicy";

        /// <summary>
        /// Registra la configuración de rate limiting.
        /// </summary>
        public static IServiceCollection AddRateLimitingConfig(
            this IServiceCollection services)
        {
            services.AddRateLimiter(options =>
            {
                options.AddFixedWindowLimiter(PolicyName, opt =>
                {
                    //Numero de request
                    opt.PermitLimit = 150;

                    //Limite de tiempo para volver hacer request 
                    opt.Window = TimeSpan.FromSeconds(5);


                    opt.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
                    opt.QueueLimit = 30;
                });

                //Lanza error de rate limit en api
                options.OnRejected = async (context, token) =>
                {
                    var response = context.HttpContext.Response;

                    response.StatusCode = StatusCodes.Status429TooManyRequests;
                    response.ContentType = "application/json";

                    var error = new
                    {
                        status = 429,
                        error = "TooManyRequests",
                        message = "Has excedido el límite de solicitudes",
                        details = "Máximo requests cada 5 segundos",
                        timestamp = DateTime.UtcNow
                    };

                    await response.WriteAsync(JsonSerializer.Serialize(error), token);
                };
            });
            return services;
        }
    }
}