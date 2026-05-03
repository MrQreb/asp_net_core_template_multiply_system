using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using WepAPI.Src.Config;
using WepAPI.Src.Systems.Usuarios.Features.Planta.Dtos;
using WepAPI.Src.Systems.Usuarios.Modules.Planta.Services;

namespace WepAPI.Src.Usuarios.Features.Plantas.Controllers;

[ApiController]

[ApiVersion("1.0")] // Version del controlador 
[Route("api/v{version:apiVersion}/plantas")] // Prefijo, nombre sistema, version de api y nombre controlador
[ApiExplorerSettings(GroupName = "usuarios-v1")] // Para agruparlo en documentacion interactiva
[Tags("CRUD de plantas")] // Nombre de la sub carpeta en documentacion
[EnableRateLimiting(RateLimitConfig.PolicyName)] //Aplica el rate limit

public class PlantaCrudController : ControllerBase
{
    private readonly PlantaCrudService _service;

    public PlantaCrudController(PlantaCrudService usersService)
    {
        _service = usersService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAllAsync()
    {
        var plantas = await _service.GetAllAsync();
        return Ok(plantas);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetByIdAsync(int id)
    {
        var user = await _service.GetByIdAsync(id);
        return user is null ? NotFound() : Ok(user);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreatePlantaDto dto)
    {
        var planta = await _service.Create(dto);
        return Ok(planta);
    }

    [HttpPatch("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdatePlantaDto dto)
    {
        var planta = await _service.Update(id, dto);
        return planta is null ? NotFound() : Ok(planta);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var removed = Ok( await _service.Delete(id) ) ;
        return removed is null ? NotFound() : NoContent();
    }
}