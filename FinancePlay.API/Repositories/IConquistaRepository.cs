using FinancePlay.API.Models;
namespace FinancePlay.API.Repositories
{
    public interface IConquistaRepository : IRepository<Conquista>
    {
        Task<Conquista?> GetByCodigoAsync(string codigo);
    }
}