using FinancePlay.API.Data;
using FinancePlay.API.Models;
using Microsoft.EntityFrameworkCore;

namespace FinancePlay.API.Repositories.Impl
{
    public class MetaRepository : Repository<Meta>, IMetaRepository
    {
        public MetaRepository(FinancePlayDbContext context) : base(context) { }

        public Task<Meta?> GetByCodigoAsync(string codigo) =>
            _dbSet.FirstOrDefaultAsync(m => m.CodigoMeta == codigo);

        public async Task<IEnumerable<Meta>> GetByUsuarioAsync(int idUsuario) =>
            await _dbSet.Where(m => m.IdUsuario == idUsuario).ToListAsync();

        public async Task CalculateAndSetStatusAsync(Meta meta)
        {
            // Basic calculation: percentual = 1 - (valor_gasto_real / valor_meta)
            if (meta.ValorMeta <= 0)
            {
                meta.PercentualEconomia = 0;
                meta.StatusMeta = "FALHOU";
            }
            else
            {
                var percentual = (meta.ValorMeta - meta.ValorGastoReal) / meta.ValorMeta;
                if (percentual < 0) percentual = 0;
                meta.PercentualEconomia = Math.Round((decimal)percentual, 4);
                // Define status
                if (meta.PercentualEconomia >= 0.99m) meta.StatusMeta = "CONCLUIDA";
                else if (meta.PercentualEconomia >= 0.50m) meta.StatusMeta = "ATIVA";
                else meta.StatusMeta = "FALHOU";
            }
            meta.DataCalculo = DateTime.Now;
            _dbSet.Update(meta);
            await _context.SaveChangesAsync();
        }
    }
}