using FinancePlay.API.Data;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace FinancePlay.API.Repositories.Impl
{
    public class Repository<T> : IRepository<T> where T : class
    {
        protected readonly FinancePlayDbContext _context;
        protected readonly DbSet<T> _dbSet;

        public Repository(FinancePlayDbContext context)
        {
            _context = context;
            _dbSet = _context.Set<T>();
        }

        public async Task AddAsync(T entity) => await _dbSet.AddAsync(entity);

        public async Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate) => await _dbSet.Where(predicate).ToListAsync();

        public async Task<IEnumerable<T>> GetAllAsync() => await _dbSet.ToListAsync();

        public async Task<T?> GetByIdAsync(int id) => await _dbSet.FindAsync(id);

        public void Remove(T entity) => _dbSet.Remove(entity);

        public void Update(T entity) => _dbSet.Update(entity);

        public Task<int> SaveChangesAsync() => _context.SaveChangesAsync();
    }
}