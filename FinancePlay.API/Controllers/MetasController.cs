using FinancePlay.API.Models;
using FinancePlay.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FinancePlay.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class MetasController : ControllerBase
    {
        private readonly IMetaService _svc;
        public MetasController(IMetaService svc) => _svc = svc;

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Meta model)
        {
            var created = await _svc.CreateAsync(model);
            return CreatedAtAction(nameof(GetByCodigo), new { codigo = created.CodigoMeta }, created);
        }

        [HttpGet("usuario/{idUsuario:int}")]
        public async Task<IActionResult> GetByUsuario(int idUsuario) =>
            Ok(await _svc.GetByUsuarioAsync(idUsuario));

        [HttpGet("{codigo}")]
        public async Task<IActionResult> GetByCodigo(string codigo)
        {
            var m = await _svc.GetByCodigoAsync(codigo);
            return m is null ? NotFound() : Ok(m);
        }

        [HttpPost("{codigo}/calcular")]
        public async Task<IActionResult> Calcular(string codigo)
        {
            try
            {
                await _svc.CalculateAsync(codigo);
                return Ok(new { message = "Cálculo executado" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }
    }
}