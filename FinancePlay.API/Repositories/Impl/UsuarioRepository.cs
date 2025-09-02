using FinancePlay.API.Data;
using FinancePlay.API.Models;
using Microsoft.EntityFrameworkCore;

namespace FinancePlay.API.Repositories.Impl
{
    public class UsuarioRepository : Repository<Usuario>, IUsuarioRepository
    {
        public UsuarioRepository(FinancePlayDbContext context) : base(context) { }

        public Task<Usuario?> GetByEmailAsync(string email) =>
            _dbSet.FirstOrDefaultAsync(u => u.Email == email);
    }
}