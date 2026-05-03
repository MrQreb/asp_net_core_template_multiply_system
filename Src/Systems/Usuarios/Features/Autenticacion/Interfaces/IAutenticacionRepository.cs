using WepAPI.Src.Systems.Usuarios.Modules.Usuario.Entities;

namespace WepAPI.Src.Usuarios.Features.Autenticacion.Interfaces
{
    public interface IAutenticacionRepository
    {
        Task<UsuarioEntity?> GetByUsuarioAsync(string usuario);
    }
}