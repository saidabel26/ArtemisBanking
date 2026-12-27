using ArtemisBanking.Core.Application.Dtos;
using ArtemisBanking.Core.Application.Features.CreditCards.Commands.Cancel;
using ArtemisBanking.Core.Application.Features.CreditCards.Commands.Issue;
using ArtemisBanking.Core.Application.Features.CreditCards.Commands.UpdateLimit;
using ArtemisBanking.Core.Application.Features.CreditCards.Queries.GetByNumber;
using ArtemisBanking.Core.Application.Features.CreditCards.Queries.GetPaged;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ArtemisBankingAPI.Controllers.v1
{
    [Route("api/credit-card")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class CreditCardsController : ControllerBase
    {
        private readonly IMediator _mediator;
        public CreditCardsController(IMediator mediator) { _mediator = mediator; }

        // GET /api/credit-card
        [HttpGet]
        public async Task<ActionResult<object>> GetPaged([FromQuery] int page = 1, [FromQuery] int size = 20, [FromQuery] string? cedula = null, [FromQuery] string? estado = null)
        {
            var result = await _mediator.Send(new GetCreditCardsPagedQuery(page, size, cedula, estado));
            return Ok(new { data = result.Items, paginacion = new { paginaActual = result.Page, totalPaginas = (int)Math.Ceiling((double)result.Total / result.Size), totalRegistros = result.Total } });
        }

        // POST /api/credit-card
        public record IssueRequest(string clienteId, decimal limite);
        [HttpPost]
        public async Task<ActionResult<CreditCardResponseDto>> Issue([FromBody] IssueRequest body)
        {
            if (body == null || string.IsNullOrWhiteSpace(body.clienteId) || body.limite <= 0)
                return BadRequest("Datos inválidos");
            var adminId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty; // Admin actual
            var cmd = new IssueCreditCardCommand(body.clienteId, body.limite, adminId, CvcPlain: string.Empty);
            var result = await _mediator.Send(cmd);
            return CreatedAtAction(nameof(GetByNumber), new { number = result.Number }, result);
        }

        // PATCH /api/credit-card/{id}/limit
        public record UpdateLimitRequest(decimal nuevoLimite);
        [HttpPatch("{id}/limit")]
        public async Task<IActionResult> UpdateLimit(string id, [FromBody] UpdateLimitRequest req)
        {
            if (string.IsNullOrWhiteSpace(id) || req == null || req.nuevoLimite <= 0) return BadRequest("Límite inválido");
            try
            {
                await _mediator.Send(new UpdateCreditCardLimitCommand(id, req.nuevoLimite));
                return NoContent();
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // PATCH /api/credit-card/{id}/cancel
        [HttpPatch("{id}/cancel")]
        public async Task<IActionResult> Cancel(string id)
        {
            if (string.IsNullOrWhiteSpace(id)) return BadRequest("Id inválido");
            try
            {
                await _mediator.Send(new CancelCreditCardCommand(id));
                return NoContent();
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // GET /api/credit-card/{id}
        [HttpGet("{number}")]
        public async Task<ActionResult<CreditCardResponseDto>> GetByNumber(string number)
        {
            var result = await _mediator.Send(new GetCreditCardByNumberQuery(number));
            if (result == null) return NotFound();
            return Ok(result);
        }
    }
}
