using FinancePlay.API.Models;

namespace FinancePlay.API.Services
{
    public interface IExtratoService
    {
        Task<IEnumerable<Extrato>> GetByUsuarioAsync(int idUsuario);
        Task<Extrato?> GetByCodigoAsync(string codigo);
    }
}