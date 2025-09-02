using FinancePlay.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FinancePlay.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ExtratosController : ControllerBase
    {
        private readonly IExtratoService _svc;
        public ExtratosController(IExtratoService svc) => _svc = svc;

        [HttpGet("usuario/{idUsuario:int}")]
        public async Task<IActionResult> GetByUsuario(int idUsuario) =>
            Ok(await _svc.GetByUsuarioAsync(idUsuario));

        [HttpGet("{codigo}")]
        public async Task<IActionResult> GetByCodigo(string codigo)
        {
            var e = await _svc.GetByCodigoAsync(codigo);
            return e is null ? NotFound() : Ok(e);
        }
    }
}