using FinancePlay.API.DTOs;
using FinancePlay.API.Helpers;
using FinancePlay.API.Models;
using FinancePlay.API.Repositories;

namespace FinancePlay.API.Services.Impl
{
    public class AuthService : IAuthService
    {
        private readonly IUsuarioRepository _usuarios;
        private readonly JwtTokenGenerator _jwt;

        public AuthService(IUsuarioRepository usuarios, JwtTokenGenerator jwt)
        {
            _usuarios = usuarios;
            _jwt = jwt;
        }

        public async Task<(bool ok, string? message, Usuario? user)> RegisterAsync(RegisterRequest request)
        {
            var exists = await _usuarios.GetByEmailAsync(request.Email);
            if (exists is not null) return (false, "E-mail já cadastrado.", null);

            var user = new Usuario
            {
                Nome = request.Nome,
                Email = request.Email,
                CodigoUsuario = request.CodigoUsuario,
                CpfHash = PasswordHasher.Hash(request.CpfPlano),
                DataNascimento = request.DataNascimento,
                SenhaHash = PasswordHasher.Hash(request.SenhaPlano)
            };

            await _usuarios.AddAsync(user);
            await _usuarios.SaveChangesAsync();
            return (true, null, user);
        }

        public async Task<(bool ok, string? message, string? token)> LoginAsync(LoginRequest request)
        {
            var user = await _usuarios.GetByEmailAsync(request.Email);
            if (user is null) return (false, "Usuário/senha inválidos.", null);

            if (!PasswordHasher.Verify(request.SenhaPlano, user.SenhaHash))
                return (false, "Usuário/senha inválidos.", null);

            var token = _jwt.GenerateToken(user);
            return (true, null, token);
        }
    }
}