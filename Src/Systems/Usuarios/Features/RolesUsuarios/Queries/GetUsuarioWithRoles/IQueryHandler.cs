namespace WepAPI.Src.Usuarios.Features.RolesUsuarios.Queries
{

    public interface IQueryHandler<TQuery, TResult>
    {
        Task<TResult?> Handle(TQuery query);
    }
}