using System.Security.Claims;
using ArtemisBanking.Core.Application.Dtos;
using ArtemisBanking.Core.Application.Dtos.Common;
using ArtemisBanking.Core.Application.Features.HermesPay.Commands.ProcessPayment;
using ArtemisBanking.Core.Application.Features.HermesPay.Queries.GetTransactions;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ArtemisBankingAPI.Controllers.v1
{
    [Route("pay")]
    [ApiController]
    [Authorize(Roles = "Admin,Commerce")]
    public class PayController : ControllerBase
    {
        private readonly IMediator _mediator;
        public PayController(IMediator mediator) { _mediator = mediator; }

        [HttpPost("process-payment/{commerceId}")]
        public async Task<IActionResult> ProcessPayment(string commerceId, [FromBody] ProcessPaymentRequestDto req)
        {
            var role = User.FindFirstValue(ClaimTypes.Role);
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            await _mediator.Send(new ProcessPaymentCommand(commerceId, req, role, userId));
            return NoContent();
        }

        [HttpGet("get-transactions/{commerceId}")]
        public async Task<ActionResult<PagedResultDto<CommerceTransactionDto>>> GetTransactions(string commerceId, [FromQuery] int page = 1, [FromQuery] int size = 20)
        {
            var role = User.FindFirstValue(ClaimTypes.Role);
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var result = await _mediator.Send(new GetCommerceTransactionsQuery(commerceId, page, size, role, userId));
            return Ok(result);
        }
    }
}
