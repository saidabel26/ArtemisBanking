using ArtemisBanking.Core.Application.Dtos;
using ArtemisBanking.Core.Application.Features.SavingsAccounts.Commands.CreateSecondary;
using ArtemisBanking.Core.Application.Features.SavingsAccounts.Queries.GetPaged;
using ArtemisBanking.Core.Application.Features.SavingsAccounts.Queries.GetTransactions;
using ArtemisBanking.Core.Application.Features.SavingsAccounts.Commands.Deposit;
using ArtemisBanking.Core.Application.Features.SavingsAccounts.Commands.CancelSecondary;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ArtemisBankingAPI.Controllers.v1
{
    [Route("api/savings-account")]
    [ApiController]
    [Authorize(Roles = "Admin")] // módulo solo Admin
    public class SavingsAccountsController : ControllerBase
    {
        private readonly IMediator _mediator;
        public SavingsAccountsController(IMediator mediator) { _mediator = mediator; }

        // GET listado paginado
        [HttpGet]
        public async Task<ActionResult<object>> GetPaged([FromQuery] int page = 1, [FromQuery] int size = 20, [FromQuery] string? cedula = null, [FromQuery] string? estado = null, [FromQuery] string? tipo = null)
        {
            var result = await _mediator.Send(new GetSavingsAccountsPagedQuery(page, size, cedula, estado, tipo));
            return Ok(new { data = result.Items, paginacion = new { paginaActual = result.Page, totalPaginas = (int)Math.Ceiling((double)result.Total / result.Size), totalRegistros = result.Total } });
        }

        // GET detalles de transacciones
        [HttpGet("{accountNumber}/transactions")]
        public async Task<ActionResult<object>> GetTransactions(string accountNumber)
        {
            var result = await _mediator.Send(new GetAccountTransactionsQuery(accountNumber));
            return Ok(new { transacciones = result });
        }

        // POST asignar cuenta secundaria a cliente
        public record CreateSecondaryRequest(string cedulaCliente, decimal balanceInicial);
        [HttpPost]
        public async Task<ActionResult<SavingsAccountDto>> CreateSecondaryForClient([FromBody] CreateSecondaryRequest body, [FromServices] ArtemisBanking.Core.Application.Interfaces.IIdentityService identity)
        {
            if (body == null || string.IsNullOrWhiteSpace(body.cedulaCliente) || body.balanceInicial < 0)
                return BadRequest("Datos inválidos");

            var id = await identity.GetUserIdByCedulaAsync(body.cedulaCliente);
            if (id is null) return NotFound();
            if (body.balanceInicial != decimal.Round(body.balanceInicial, 2)) return BadRequest("Importe no válido");
            var createCmd = new CreateSecondaryAccountCommand(id, body.balanceInicial);
            var account = await _mediator.Send(createCmd);


            return Created($"/api/savings-account/{account.Number}", account);
        }

        // PATCH cancelar cuenta secundaria
        [HttpPatch("{number}/cancel")]
        public async Task<IActionResult> CancelSecondary(string number)
        {
            if (string.IsNullOrWhiteSpace(number)) return BadRequest("Número inválido");
            try
            {
                await _mediator.Send(new CancelSecondaryAccountCommand(number));
                return NoContent();
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
            catch (InvalidOperationException ex)
            {
                // Mensaje para cuenta principal o regla de negocio
                return BadRequest(ex.Message);
            }
        }
    }
}
