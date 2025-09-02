using FinancePlay.API.Models;

namespace FinancePlay.API.Services
{
    public interface ITransacaoService
    {
        Task<IEnumerable<Transacao>> GetByExtratoAsync(int idExtrato);
        Task<Transacao?> GetByCodigoAsync(string codigo);
    }
}