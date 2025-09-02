using FinancePlay.API.Models;
using FinancePlay.API.Repositories;

namespace FinancePlay.API.Services.Impl
{
    public class TransacaoService : ITransacaoService
    {
        private readonly ITransacaoRepository _repo;
        public TransacaoService(ITransacaoRepository repo) => _repo = repo;

        public Task<Transacao?> GetByCodigoAsync(string codigo) => _repo.GetByCodigoAsync(codigo);

        public Task<IEnumerable<Transacao>> GetByExtratoAsync(int idExtrato) => _repo.GetByExtratoAsync(idExtrato);
    }
}