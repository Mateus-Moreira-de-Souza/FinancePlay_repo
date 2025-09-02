using FinancePlay.API.Models;
using FinancePlay.API.Repositories;

namespace FinancePlay.API.Services.Impl
{
    public class UsuarioService : IUsuarioService
    {
        private readonly IUsuarioRepository _repo;
        public UsuarioService(IUsuarioRepository repo) => _repo = repo;

        public Task<IEnumerable<Usuario>> GetAllAsync() => _repo.GetAllAsync();

        public Task<Usuario?> GetByIdAsync(int id) => _repo.GetByIdAsync(id);
    }
}