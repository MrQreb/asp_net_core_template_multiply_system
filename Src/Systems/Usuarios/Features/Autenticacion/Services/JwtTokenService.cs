using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using WepAPI.Src.Usuarios.Features.Rol.Dto;
using WepAPI.Src.WEP.Modules.Users.Dtos;

namespace WepAPI.Src.Usuarios.Features.Autenticacion.Services
{
    /// <summary>
    /// Servicio responsable de generar tokens JWT para el contexto de autenticación del módulo de usuarios.
    /// </summary>
    /// <remarks>
    /// Este servicio toma la configuración del JWT desde <c>Jwt:Key</c>, <c>Jwt:Issuer</c>,
    /// <c>Jwt:Audience</c> y <c>Jwt:ExpiresMinutes</c>.
    /// 
    /// El token incluye los claims básicos del usuario y los roles asociados al contexto actual.
    /// En esta implementación, los roles se emiten con prefijo <c>Usuarios:</c> para evitar
    /// conflictos con otros contextos o módulos que puedan usar nombres de rol iguales.
    /// 
    /// Si otro sistema genera un rol con el mismo nombre pero distinto contexto, no debería
    /// coincidir si el prefijo es diferente.
    /// </remarks>
    public class JwtTokenService
    {
        private readonly IConfiguration _configuration;

        /// <summary>
        /// Inicializa una nueva instancia de <see cref="JwtTokenService"/>.
        /// </summary>
        /// <param name="configuration">Configuración de la aplicación usada para leer los valores del JWT.</param>
        public JwtTokenService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        /// <summary>
        /// Genera un token JWT firmado para un usuario autenticado.
        /// </summary>
        /// <param name="usuario">Información básica del usuario autenticado.</param>
        /// <param name="roles">Lista de roles asignados al usuario.</param>
        /// <returns>Un string con el JWT generado y firmado.</returns>
        /// <exception cref="InvalidOperationException">
        /// Se lanza si no existe el valor de <c>Jwt:Key</c> en la configuración.
        /// </exception>
        public string GenerateToken(UsuarioResponseDto usuario, List<RolUsuarioDto> roles)
        {   

            ///Variables de entono
            var key = _configuration["Jwt:Key"]
                ?? throw new InvalidOperationException("Jwt:Key no configurado");

            var issuer = _configuration["Jwt:Issuer"];
            var audience = _configuration["Jwt:Audience"];

            var expiresMinutes = int.TryParse(
                _configuration["Jwt:ExpiresMinutes"],
                out var minutes
            ) ? minutes : 120;

            var claims = new List<Claim>
            {
                //Para que identifique de donde se emite el contexto el jwt
                new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
                new Claim(ClaimTypes.Name, usuario.Usuario),
                new Claim("context", "Usuarios")
            };

            foreach (var rol in roles
                .Where(r => !string.IsNullOrWhiteSpace(r.Nombre))
                .Select(r => r.Nombre)
                .Distinct())
            {
                claims.Add(new Claim(ClaimTypes.Role, $"Usuarios:{rol}"));
            }

            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(expiresMinutes),
                signingCredentials: credentials
            );
            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}