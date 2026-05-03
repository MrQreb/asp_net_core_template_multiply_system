using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using WepAPI.Src.Config;
using WepAPI.Src.Usuarios.Features.Rol.Services;
using WepAPI.Src.Usuarios.Features.RolesUsuarios.Dto;
namespace WepAPI.Src.Usuarios.Features.Rol.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/usuarios/roles")]
[ApiExplorerSettings(GroupName = "usuarios-v1")]
[Tags("Gestión de roles por usuario")]
[EnableRateLimiting(RateLimitConfig.PolicyName)]
public class RolesUsuarioController : ControllerBase
{
    private readonly RolesUsuarioService _service;

    public RolesUsuarioController(RolesUsuarioService service)
    {
        _service = service;
    }

    [HttpGet("{usuarioId}")]
    public async Task<IActionResult> GetRoles(int usuarioId)
    {
        var roles = await _service.GetRolesByUsuario(usuarioId);
        return Ok(roles);
    }

    [HttpPost("{usuarioId}/{rolId}")]
    public async Task<IActionResult> AssignRole(int usuarioId, int rolId)
    {
        var result = await _service.AssignRole(usuarioId, rolId);
        return CreatedAtAction(nameof(GetRoles), new { usuarioId }, result);
    }

    /// <summary>
    /// Elimina los roles previos existentes que no se enviden en bae al id del rol.
    /// Necesita de lista de id de roles
    /// Id del usuario
    /// </summary>
    /// <param name="dto">Lista ids roles, id del usuario</param>
    /// <returns>Task IActionReuslt</returns>
    [HttpPost("remplazar-multiples")]
    public async Task<IActionResult> ReplaceRoles([FromBody] CreateMultipliRolesUsuarioDto dto)
    {
        await _service.ReplaceRoles(dto);

        return Ok();
    }

    [HttpDelete("{usuarioId}/{rolId}")]
    public async Task<IActionResult> RemoveRole(int usuarioId, int rolId)
    {
        await _service.RemoveRole(usuarioId, rolId);
        return NoContent();
    }

    [HttpDelete("{usuarioId}")]
    public async Task<IActionResult> RemoveAll(int usuarioId)
    {
        await _service.RemoveAllRoles(usuarioId);
        return NoContent();
    }
}