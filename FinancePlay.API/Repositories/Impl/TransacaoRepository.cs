using FinancePlay.API.Data;
using FinancePlay.API.Models;
using Microsoft.EntityFrameworkCore;

namespace FinancePlay.API.Repositories.Impl
{
    public class TransacaoRepository : Repository<Transacao>, ITransacaoRepository
    {
        public TransacaoRepository(FinancePlayDbContext context) : base(context) { }

        public async Task<IEnumerable<Transacao>> GetByExtratoAsync(int idExtrato) =>
            await _dbSet.Where(t => t.IdExtrato == idExtrato).ToListAsync();

        public Task<Transacao?> GetByCodigoAsync(string codigo) =>
            _dbSet.FirstOrDefaultAsync(t => t.CodigoTransacao == codigo);
    }
}