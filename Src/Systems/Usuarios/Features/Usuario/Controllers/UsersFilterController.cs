using Microsoft.AspNetCore.Mvc;
using WepAPI.Src.Systems.Usuarios.Services;
using WepAPI.Src.Usuarios.Features.Users.Dtos;
using WepAPI.Src.Shared.Pagination;
using Microsoft.AspNetCore.RateLimiting;
using WepAPI.Src.Config;
namespace WepAPI.Src.Usuarios.Features.Users;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/usuarios/filtros")]
[ApiExplorerSettings(GroupName = "usuarios-v1")]
[Tags("Filtros de usuarios")]
[EnableRateLimiting(RateLimitConfig.PolicyName)] //Aplica el rate limit
public class UsersFilterController : ControllerBase
{
    private readonly UsersFilterService _service;

    public UsersFilterController(UsersFilterService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> FindByFilters([FromQuery] UsuarioFilterDto filters, [FromQuery] PaginationQuery pagination)
    {
        var result = await _service.FindByFiltersPagedAsync(filters, pagination);
        return Ok(result);
    }
}
