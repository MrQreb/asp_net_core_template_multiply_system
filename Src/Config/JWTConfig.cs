using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using System.Security.Claims;

namespace WepAPI.Src.Config
{
    using Microsoft.AspNetCore.Authentication.JwtBearer;
    using Microsoft.IdentityModel.Tokens;
    using System.Security.Claims;
    using System.Text;

    namespace WepAPI.Src.Config
    {
        public static class JwtConfig
        {
            public static IServiceCollection AddJwtConfiguration(
                this IServiceCollection services,
                IConfiguration configuration
            )
            {
                var secretKey = configuration["Jwt:Key"];
                var issuer = configuration["Jwt:Issuer"];
                var audience = configuration["Jwt:Audience"];

                services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                    .AddJwtBearer(options =>
                    {
                        options.TokenValidationParameters = new TokenValidationParameters
                        {
                            ValidateIssuer = true,
                            ValidateAudience = true,
                            ValidateLifetime = true,
                            ValidateIssuerSigningKey = true,
                            ValidIssuer = issuer,
                            ValidAudience = audience,
                            IssuerSigningKey = new SymmetricSecurityKey(
                                Encoding.UTF8.GetBytes(secretKey!)
                            ),
                            RoleClaimType = ClaimTypes.Role
                        };
                    });

                //Configuracion para difentes politicas y no choquen los roles
                services.AddAuthorization(options =>
                {
                    options.AddPolicy("UsuariosOnly", policy =>
                    {
                        policy.RequireClaim("context", "Usuarios");
                    });

                    options.AddPolicy("WepOnly", policy =>
                    {
                        policy.RequireClaim("context", "WEP");
                    });


                    options.AddPolicy("AppTagsOnly", policy =>
                    {
                        policy.RequireClaim("context", "AppTags");
                    });
                });

                return services;
            }
        }

    }
}