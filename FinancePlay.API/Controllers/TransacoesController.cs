using FinancePlay.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FinancePlay.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class TransacoesController : ControllerBase
    {
        private readonly ITransacaoService _svc;
        public TransacoesController(ITransacaoService svc) => _svc = svc;

        [HttpGet("extrato/{idExtrato:int}")]
        public async Task<IActionResult> GetByExtrato(int idExtrato) =>
            Ok(await _svc.GetByExtratoAsync(idExtrato));

        [HttpGet("{codigo}")]
        public async Task<IActionResult> GetByCodigo(string codigo)
        {
            var t = await _svc.GetByCodigoAsync(codigo);
            return t is null ? NotFound() : Ok(t);
        }
    }
}