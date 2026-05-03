using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using WepAPI.Src.Config;
using WepAPI.Src.Usuarios.Features.RolesUsuarios.Queries;
namespace WepAPI.Src.Usuarios.Features.Rol.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/usuarios-roles/queries")]
[ApiExplorerSettings(GroupName = "usuarios-v1")]
[Tags("Roles de usuario con CQRS")]
[EnableRateLimiting(RateLimitConfig.PolicyName)]
public class RolesUsuariosQueriesController : ControllerBase
{
    private readonly IQueryHandler<GetUsuarioWithRolesQuery, GetUsuarioWithRolesResponse> _handler;

    public RolesUsuariosQueriesController(
        IQueryHandler<GetUsuarioWithRolesQuery, GetUsuarioWithRolesResponse> handler)
    {
        _handler = handler;
    }

    [HttpGet("{usuarioId}")]
    public async Task<IActionResult> GetRoles(int usuarioId)
    {
        var query = new GetUsuarioWithRolesQuery(usuarioId);


        var result = await _handler.Handle(query);

        if (result is null)
            return NotFound();

        return Ok(result);
    }


}