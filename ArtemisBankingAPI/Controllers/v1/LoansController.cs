using ArtemisBanking.Core.Application.Dtos;
using ArtemisBanking.Core.Application.Features.Loans.Commands.Assign;
using ArtemisBanking.Core.Application.Features.Loans.Queries.GetByNumber;
using ArtemisBanking.Core.Application.Features.Loans.Queries.GetPaged;
using ArtemisBanking.Core.Application.Features.Loans.Commands.ChangeRate;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ArtemisBankingAPI.Controllers.v1
{
    [Route("api/loan")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class LoansController : ControllerBase
    {
        private readonly IMediator _mediator;
        public LoansController(IMediator mediator) { _mediator = mediator; }

        [HttpGet]
        public async Task<ActionResult<object>> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 20, [FromQuery] string? estado = null, [FromQuery] string? cedula = null)
        {
            var (items, p, s, total) = await _mediator.Send(new GetLoansPagedQuery(page, pageSize, estado, cedula));
            var totalPages = (int)Math.Ceiling((double)total / s);
            return Ok(new { data = items, paginacion = new { paginaActual = p, totalPaginas = totalPages } });
        }

        // POST /api/loan
        public record LoanAssignApiRequest(string clienteId, decimal monto, double interesAnual, int plazoMeses);
        [HttpPost]
        public async Task<ActionResult<LoanResponseDto>> Create([FromBody] LoanAssignApiRequest body)
        {
            if (body == null || string.IsNullOrWhiteSpace(body.clienteId) || body.monto <= 0 || body.interesAnual <= 0 || body.plazoMeses <= 0)
                return BadRequest("Datos incompletos o inválidos");
            var adminId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
            var cmd = new AssignLoanCommand(body.clienteId, body.monto, body.interesAnual, body.plazoMeses, adminId);
            try
            {
                var result = await _mediator.Send(cmd);
                return CreatedAtAction(nameof(GetByNumber), new { number = result.Number }, result);
            }
            catch (InvalidOperationException ex)
            {

                if (ex.Message.Contains("alto riesgo", StringComparison.OrdinalIgnoreCase) || ex.Message.Contains("riesgo", StringComparison.OrdinalIgnoreCase))
                    return Conflict(ex.Message);
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("{number}")]
        public async Task<ActionResult<LoanResponseDto>> GetByNumber(string number)
        {
            var result = await _mediator.Send(new GetLoanByNumberQuery(number));
            if (result == null) return NotFound();
            return Ok(result);
        }

        public record ChangeRateRequest(double nuevaTasa);
        [HttpPatch("{number}/rate")]
        public async Task<IActionResult> ChangeRate(string number, [FromBody] ChangeRateRequest req)
        {
            if (req.nuevaTasa <= 0) return BadRequest("Tasa invalida");
            await _mediator.Send(new ChangeLoanRateCommand(number, req.nuevaTasa));
            return NoContent();
        }
    }
}
