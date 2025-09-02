using FinancePlay.API.Data;
using FinancePlay.API.Models;
using Microsoft.EntityFrameworkCore;

namespace FinancePlay.API.Repositories.Impl
{
    public class UsuarioConquistaRepository : Repository<UsuarioConquista>, IUsuarioConquistaRepository
    {
        public UsuarioConquistaRepository(FinancePlayDbContext ctx) : base(ctx) { }
        public async Task<IEnumerable<UsuarioConquista>> GetByUsuarioAsync(int idUsuario) =>
            await _dbSet.Where(uc => uc.IdUsuario == idUsuario).ToListAsync();
    }
}