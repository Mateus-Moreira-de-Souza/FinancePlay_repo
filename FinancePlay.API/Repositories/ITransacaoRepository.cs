using FinancePlay.API.Models;

namespace FinancePlay.API.Repositories
{
    public interface ITransacaoRepository : IRepository<Transacao>
    {
        Task<IEnumerable<Transacao>> GetByExtratoAsync(int idExtrato);
        Task<Transacao?> GetByCodigoAsync(string codigo);
    }
}