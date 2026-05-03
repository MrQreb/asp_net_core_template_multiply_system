

using WepAPI.Src.Systems.Usuarios.Modules.Usuario.Entities;

namespace WepAPI.Src.Systems.Usuarios.Repositories;

/// <summary>
/// Define las operaciones de acceso a datos para la entidad Usuario.
/// </summary>
public interface IUsuarioCrudRepository : ICrudRepository<UsuarioEntity, int>
{

        Task<bool> CheckIfExistByUsuario(string usuario);
        Task Disabled(UsuarioEntity entity);
        Task Enable(UsuarioEntity entity);

}