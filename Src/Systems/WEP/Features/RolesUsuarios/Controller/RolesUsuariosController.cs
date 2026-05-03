using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using WepAPI.Src.Config;
using WepAPI.Src.Shared.Result;
using WepAPI.Src.Wep.Features.Rol.Services;

namespace WepAPI.Src.Wep.Features.Rol.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/wep/usuarios-roles")]
[ApiExplorerSettings(GroupName = "wep-v1")]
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

    [HttpPost("{usuarioId}/roles/{rolId}")]
    public async Task<IActionResult> AssignRole(int usuarioId, int rolId)
    {
        var result = await _service.AssignRole(usuarioId, rolId);
        return result.ToActionResult();
    }

    [HttpDelete("{usuarioId}/roles/{rolId}")]
    public async Task<IActionResult> RemoveRole(int usuarioId, int rolId)
    {
        await _service.RemoveRole(usuarioId, rolId);
        return Ok();
    }

    [HttpPost("{usuarioId}/usuarios/asignar-roles/roles")]
    public async Task<IActionResult> AssignRoles(int usuarioId, [FromBody] List<int> rolesIds)
    {
        var result = await _service.AssignRoles(usuarioId, rolesIds);
        return result.ToActionResult();
    }

    [HttpDelete("{usuarioId}/roles")]
    public async Task<IActionResult> RemoveAll(int usuarioId)
    {
        await _service.RemoveAllRoles(usuarioId);
        return Ok();
    }
}