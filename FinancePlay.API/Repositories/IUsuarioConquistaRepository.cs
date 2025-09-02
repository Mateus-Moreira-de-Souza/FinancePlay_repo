using FinancePlay.API.Models;
namespace FinancePlay.API.Repositories
{
    public interface IUsuarioConquistaRepository : IRepository<UsuarioConquista>
    {
        Task<IEnumerable<UsuarioConquista>> GetByUsuarioAsync(int idUsuario);
    }
}