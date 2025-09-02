using FinancePlay.API.Models;

namespace FinancePlay.API.Services
{
    public interface IUsuarioService
    {
        Task<IEnumerable<Usuario>> GetAllAsync();
        Task<Usuario?> GetByIdAsync(int id);
    }
}