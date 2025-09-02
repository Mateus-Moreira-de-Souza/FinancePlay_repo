using FinancePlay.API.Data;
using FinancePlay.API.Models;
using Microsoft.EntityFrameworkCore;

namespace FinancePlay.API.Repositories.Impl
{
    public class ConquistaRepository : Repository<Conquista>, IConquistaRepository
    {
        public ConquistaRepository(FinancePlayDbContext ctx) : base(ctx) { }
        public Task<Conquista?> GetByCodigoAsync(string codigo) => _dbSet.FirstOrDefaultAsync(c => c.Codigo == codigo);
    }
}