using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using WepAPI.Src.Config;
using WepAPI.Src.Systems.Wep.Features.Rol.Services;
using WepAPI.Src.Wep.Features.Rol.Dto;

namespace WepAPI.Src.Wep.Features.Rol.Contoller;

[ApiController]
[ApiVersion("1.0")] // Version del controlador 
[Route("api/v{version:apiVersion}/wep/roles")] // Prefijo, nombre sistema, version de api y nombre controlador
[ApiExplorerSettings(GroupName = "wep-v1")] // Para agruparlo en documentacion interactiva
[Tags("CRUD de los roles")] // Nombre de la sub carpeta en documentacion
[EnableRateLimiting(RateLimitConfig.PolicyName)] //Aplica el rate limit
public class RolCrudController : ControllerBase
{
    private readonly RolCrudService _service;

    public RolCrudController(RolCrudService usersService)
    {
        _service = usersService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAllAsync()
    {
        var users = await _service.GetAllAsync();
        return Ok(users);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateRolDto dto)
    {

        var rol = await _service.Create(dto);
        return Ok(rol);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetByIdAsync(int id)
    {
        var rol = await _service.GetByIdAsync(id);
        return rol is null ? NotFound() : Ok(rol);
    }

    [HttpPatch("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateRolDto dto)
    {
        var rol = await _service.Update(id, dto);
        return rol is null ? NotFound() : Ok(rol);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var removed = await _service.Delete(id);
        return removed ? Ok() : NotFound();
    }
}