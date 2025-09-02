using FinancePlay.API.Data;
using FinancePlay.API.Models;
using Microsoft.EntityFrameworkCore;

namespace FinancePlay.API.Repositories.Impl
{
    public class ExtratoRepository : Repository<Extrato>, IExtratoRepository
    {
        public ExtratoRepository(FinancePlayDbContext context) : base(context) { }

        public Task<Extrato?> GetByCodigoAsync(string codigo) =>
            _dbSet.FirstOrDefaultAsync(e => e.CodigoExtrato == codigo);

        public async Task<IEnumerable<Extrato>> GetByUsuarioAsync(int idUsuario) =>
            await _dbSet.Where(e => e.IdUsuario == idUsuario).ToListAsync();
    }
}