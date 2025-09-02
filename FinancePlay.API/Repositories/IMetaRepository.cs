using FinancePlay.API.Models;

namespace FinancePlay.API.Repositories
{
    public interface IMetaRepository : IRepository<Meta>
    {
        Task<IEnumerable<Meta>> GetByUsuarioAsync(int idUsuario);
        Task<Meta?> GetByCodigoAsync(string codigo);
        Task CalculateAndSetStatusAsync(Meta meta);
    }
}