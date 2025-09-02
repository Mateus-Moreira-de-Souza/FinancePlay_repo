using FinancePlay.API.Models;
using FinancePlay.API.Repositories;

namespace FinancePlay.API.Services.Impl
{
    public class ExtratoService : IExtratoService
    {
        private readonly IExtratoRepository _repo;
        public ExtratoService(IExtratoRepository repo) => _repo = repo;

        public Task<Extrato?> GetByCodigoAsync(string codigo) => _repo.GetByCodigoAsync(codigo);

        public Task<IEnumerable<Extrato>> GetByUsuarioAsync(int idUsuario) => _repo.GetByUsuarioAsync(idUsuario);
    }
}