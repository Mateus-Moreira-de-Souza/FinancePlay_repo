using FinancePlay.API.Models;

namespace FinancePlay.API.Services
{
    public interface IMetaService
    {
        Task<Meta> CreateAsync(Meta model);
        Task<IEnumerable<Meta>> GetByUsuarioAsync(int idUsuario);
        Task<Meta?> GetByCodigoAsync(string codigo);
        Task CalculateAsync(string codigo);
    }
}