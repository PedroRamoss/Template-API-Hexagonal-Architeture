using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Template.Domain.Services;

namespace Template.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MedicoController : ControllerBase
    {
        private readonly IMedicoService _medicoService;

        public MedicoController(IMedicoService medicoService)
        {
            _medicoService = medicoService;
        }

        [HttpGet("Obter-Medicos")]
        public async Task<IActionResult> ObterMedicosAsync(CancellationToken cancellationToken)
        {
            return Ok(await _medicoService.ObterMedicosAsync(cancellationToken));
        }
    }
}
