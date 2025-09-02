using FinancePlay.API.DTOs;
using FinancePlay.API.Models;

namespace FinancePlay.API.Services
{
    public interface IAuthService
    {
        Task<(bool ok, string? message, Usuario? user)> RegisterAsync(RegisterRequest request);
        Task<(bool ok, string? message, string? token)> LoginAsync(LoginRequest request);
    }
}