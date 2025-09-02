using FinancePlay.API.DTOs;
using FinancePlay.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace FinancePlay.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _auth;
        public AuthController(IAuthService auth) => _auth = auth;

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterRequest request)
        {
            var (ok, message, user) = await _auth.RegisterAsync(request);
            if (!ok) return BadRequest(new { error = message });
            return Ok(new { id = user!.Id, email = user.Email });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequest request)
        {
            var (ok, message, token) = await _auth.LoginAsync(request);
            if (!ok) return Unauthorized(new { error = message });
            return Ok(new LoginResponse { Token = token!, ExpiraEmMinutos = 240 });
        }
    }
}