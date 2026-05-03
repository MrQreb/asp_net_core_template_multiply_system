using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using WepAPI.Src.Config;
using WepAPI.Src.Shared.Result;
using WepAPI.Src.Systems.Usuarios.Services;
using WepAPI.Src.Usuarios.Features.Users.Dtos;
namespace WepAPI.Src.Usuarios.Features.Users;

[ApiController]
[ApiVersion("1.0")] // Version del controlador 
[Route("api/v{version:apiVersion}/usuarios")] // Prefijo, nombre sistema, version de api y nombre controlador
[ApiExplorerSettings(GroupName = "usuarios-v1")] // Para agruparlo en documentacion interactiva
[Tags("CRUD de los usuarios")] // Nombre de la sub carpeta en documentacion
[EnableRateLimiting(RateLimitConfig.PolicyName)] //Aplica el rate limit
public class UsersCrudController : ControllerBase
{
    private readonly UsuarioCrudService _service;

    public UsersCrudController(UsuarioCrudService usersService)
    {
        _service = usersService;
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetByIdAsync(int id)
    {
        var result = await _service.GetByIdAsync(id);
        return result.ToActionResult();
    }

    [HttpPost]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> Create([FromForm] CreateUsuarioDto dto)
    {
        var result = await _service.Create(dto);
        return result.ToActionResult();
    }

    [HttpPatch("{id}")]
    [Consumes("multipart/form-data")]

    public async Task<IActionResult> Update(int id, [FromForm] UpdateUsuarioDto dto)
    {
        var result = await _service.Update(id, dto);
        return result.ToActionResult();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _service.Delete(id);
        return result.ToActionResult();
    }

    [HttpDelete("desactivar/{id}")]
    public async Task<IActionResult> Disabled(int id)
    {
        var result = await _service.Disabled(id);
        return result.ToActionResult();
    }

    [HttpPost("activar/{id}")]
    public async Task<IActionResult> Enable(int id)
    {
        var result = await _service.Enable(id);
        return result.ToActionResult();
    }
}