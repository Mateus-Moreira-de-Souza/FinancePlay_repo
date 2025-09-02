using FinancePlay.API.Models;

namespace FinancePlay.API.Repositories
{
    public interface IExtratoRepository : IRepository<Extrato>
    {
        Task<Extrato?> GetByCodigoAsync(string codigo);
        Task<IEnumerable<Extrato>> GetByUsuarioAsync(int idUsuario);
    }
}