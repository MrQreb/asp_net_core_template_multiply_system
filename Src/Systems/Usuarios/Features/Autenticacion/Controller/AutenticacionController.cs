using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using WepAPI.Src.Config;
using WepAPI.Src.Shared.Result;
using WepAPI.Src.Usuarios.Features.Autenticacion;
using WepAPI.Src.Usuarios.Features.Autenticacion.Repositories;
namespace WepAPI.Src.Usuarios.Features.Users;

[ApiController]
[ApiVersion("1.0")] // Version del controlador 
[Route("api/v{version:apiVersion}/autenticacion")] // Prefijo, nombre sistema, version de api y nombre controlador
[ApiExplorerSettings(GroupName = "usuarios-v1")] // Para agruparlo en documentacion interactiva
[Tags("Autenticacion")] // Nombre de la sub carpeta en documentacion
[EnableRateLimiting(RateLimitConfig.PolicyName)] //Aplica el rate limit
public class AutenticacionController : ControllerBase
{
    private readonly AutenticacionService _service;

    public AutenticacionController(AutenticacionService service)
    {
        _service = service;
    }

    [HttpPost]
    public async Task<IActionResult> Login([FromBody] LoginDto dto)
    {
        var result = await _service.Login(dto);
        return result.ToActionResult();
    }

    [Authorize(Policy = "UsuariosOnly", Roles = "Usuarios:Usuarios")]
    [HttpGet]
    public async Task<IActionResult> Hola()
    {
        return Ok();
    }
}