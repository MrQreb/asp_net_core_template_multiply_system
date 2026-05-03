using WepAPI.Src.Wep.Features.Rol.Entities;

namespace WepAPI.Src.Wep.Features.Rol.Interfaces
{
    /// <summary>
    /// Reglas para el repositorio del crud del Rol
    /// </summary>
    public interface IRolCrudRepository : ICrudRepository<RolEntity, int>
    {
    }
}