using WepAPI.Src.Usuarios.Features.Rol.Entities;

namespace WepAPI.Src.Usuarios.Features.Rol.Interfaces
{
    /// <summary>
    /// Reglas para el repositorio del crud del Rol
    /// </summary>
    public interface IRolCrudRepository : ICrudRepository<RolEntity, int>
    {
    }
}