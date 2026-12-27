using ArtemisBanking.Core.Application.Dtos;
using ArtemisBanking.Core.Application.Features.Commerces.Commands.ChangeStatus;
using ArtemisBanking.Core.Application.Features.Commerces.Commands.Create;
using ArtemisBanking.Core.Application.Features.Commerces.Commands.Update;
using ArtemisBanking.Core.Application.Features.Commerces.Queries.GetById;
using ArtemisBanking.Core.Application.Features.Commerces.Queries.GetPaged;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ArtemisBankingAPI.Controllers.v1
{
    [Route("api/commerce")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class CommercesController : ControllerBase
    {
        private readonly IMediator _mediator;
        public CommercesController(IMediator mediator) { _mediator = mediator; }

        [HttpGet]
        public async Task<ActionResult<object>> Get([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
        {
            var result = await _mediator.Send(new GetCommercesPagedQuery(page, pageSize, false));
            var items = result.Items;
            var p = result.Page;
            var s = result.Size;
            var total = result.Total;
            var totalPages = (int)Math.Ceiling((double)total / s);
            return Ok(new { data = items, paginacion = new { paginaActual = p, totalPaginas = totalPages, totalComercios = total } });
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<CommerceDto>> GetById(string id)
        {
            var result = await _mediator.Send(new GetCommerceByIdQuery(id));
            if (result == null) return NotFound();
            return Ok(result);
        }

        [HttpPost]
        public async Task<ActionResult<CommerceDto>> Create([FromBody] CommerceCreateRequestDto req)
        {
            var created = await _mediator.Send(new CreateCommerceCommand(req));
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(string id, [FromBody] CommerceUpdateRequestDto req)
        {
            await _mediator.Send(new UpdateCommerceCommand(id, req));
            return NoContent();
        }

        [HttpPatch("{id}")]
        public async Task<IActionResult> ChangeStatus(string id, [FromBody] ChangeCommerceStatusRequestDto req)
        {
            await _mediator.Send(new ChangeCommerceStatusCommand(id, req.Status));
            return NoContent();
        }
    }
}
