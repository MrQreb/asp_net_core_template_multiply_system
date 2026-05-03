using Microsoft.AspNetCore.Identity;
using WepAPI.Src.Shared.Result;
using WepAPI.Src.Systems.Usuarios.Modules.Usuario.Entities;
using WepAPI.Src.Usuarios.Features.Autenticacion.Interfaces;
using WepAPI.Src.Usuarios.Features.Autenticacion.Services;
using WepAPI.Src.Usuarios.Features.Rol.Dto;
using WepAPI.Src.Usuarios.Features.Rol.Services;
using WepAPI.Src.Wep.Features.RolesUsuarios;
using WepAPI.Src.WEP.Modules.Users.Dtos;
using RolesUsuarioWEP = WepAPI.Src.Wep.Features.Rol.Services.RolesUsuarioService;

namespace WepAPI.Src.Usuarios.Features.Autenticacion.Repositories
{
    public class AutenticacionService
    {
        private readonly IAutenticacionRepository _repository;
        private readonly RolesUsuarioService _rolesService;
        private readonly RolesUsuarioWEP _rolesWepService;
        private readonly JwtTokenService _jwtTokenService;

        private readonly IPasswordHasher<UsuarioResponseDto> _passwordHasher;

        public AutenticacionService(
            IAutenticacionRepository repository,
            RolesUsuarioService rolesService,
            JwtTokenService jwtTokenService,
            IPasswordHasher<UsuarioResponseDto> passwordHasher,
            RolesUsuarioWEP rolesWepService
        )
        {
            _repository = repository;
            _rolesService = rolesService;
            _jwtTokenService = jwtTokenService;
            _passwordHasher = passwordHasher;
            _rolesWepService = rolesWepService;
        }


        /// <summary>
        /// Valida si el usuario existe, no está eliminado y está activo.
        /// </summary>
        /// <param name="usuario">Entidad del usuario a validar.</param>
        private Result<AuthResponseDto>? ValidateUsuario(UsuarioEntity? usuario)
        {
            if (usuario is null)
                return Result<AuthResponseDto>.NotFound("No existe el usuario");

            if (usuario.EstaEliminado)
                return Result<AuthResponseDto>.Unauthorized("Usuario eliminado");

            if (!usuario.EstaActivo)
                return Result<AuthResponseDto>.Unauthorized("Cuenta inactiva");

            return null;
        }

        /// <summary>
        /// Valida que la contraseña proporcionada coincida con la almacenada.
        /// </summary>
        /// <param name="usuario">Entidad del usuario.</param>
        /// <param name="password">Contraseña en texto plano a verificar.</param>
        private Result<AuthResponseDto>? ValidateContrasena(UsuarioEntity usuario, string password)
        {
            if (usuario.Contrasena != password)
                return Result<AuthResponseDto>.Unauthorized("Contraseña incorrecta");

            return null;
        }

        /// <summary>
        /// Valida que el usuario tenga al menos un rol asignado.
        /// </summary>
        /// <param name="roles">Lista de roles del usuario.</param>
        private Result<AuthResponseDto>? ValidateRoles(List<RolUsuarioDto> roles)
        {
            if (roles.Count == 0)
                return Result<AuthResponseDto>.Unauthorized("Cuenta creada, pero no tiene roles asignados");
            return null;
        }


        /// <summary>
        /// Autentica a un usuario y retorna el token JWT junto con su información.
        /// </summary>
        public async Task<Result<AuthResponseDto>> Login(LoginDto dto)
        {
            var usuario = await _repository.GetByUsuarioAsync(dto.Usuario);

            var usuarioError = ValidateUsuario(usuario);
            if (usuarioError is not null) return usuarioError;

            var contrasenaError = ValidateContrasena(usuario!, dto.Contrasena);
            if (contrasenaError is not null) return contrasenaError;

            var usuarioResponse = UsuarioResponseDto.FromEntity(usuario!);
            
            //Hasear contrasena 
            usuarioResponse.Contrasena = _passwordHasher.HashPassword(usuarioResponse, dto.Contrasena);

            //Buscar los roles de sistema de usuarios
            var roles = await _rolesService.GetRolesByUsuario(usuarioResponse.Id);

            //Buscar los roles del sistema Wep
            var rolesWep = await _rolesWepService.GetRolesByUsuario(usuarioResponse.Id);
            

            var rolesError = ValidateRoles(roles);
            if (rolesError is not null) return rolesError;

            var token = _jwtTokenService.GenerateToken(usuarioResponse, roles);

            return Result<AuthResponseDto>.Success(new AuthResponseDto
            {
                Usuario = usuarioResponse,
                SistemaUsuariosDto = new SistemaUsuariosDto
                {
                    Roles = roles,
                    Token = token
                },
                SistemaWepDto = new SistemaWepDto
                {
                    Roles = rolesWep,
                    Token = ""
                }
            });
        }
    }
}