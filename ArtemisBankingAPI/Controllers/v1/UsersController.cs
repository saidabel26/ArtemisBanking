using ArtemisBanking.Core.Application.Dtos;
using ArtemisBanking.Core.Application.Dtos.Common;
using ArtemisBanking.Core.Application.Features.Users.Commands.Create;
using ArtemisBanking.Core.Application.Features.Users.Commands.Delete;
using ArtemisBanking.Core.Application.Features.Users.Commands.Update;
using ArtemisBanking.Core.Application.Features.Users.Queries.GetAll;
using ArtemisBanking.Core.Application.Features.Users.Queries.GetById;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ArtemisBankingAPI.Controllers.v1
{
    [Route("api/users")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class UsersController : ControllerBase
    {
        private readonly IMediator _mediator;
        public UsersController(IMediator mediator) { _mediator = mediator; }

        [HttpGet]
        public async Task<ActionResult<object>> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 20, [FromQuery] string? rol = null)
        {
            var result = await _mediator.Send(new GetAllUsersQuery(page, pageSize, rol));
            var totalPages = (int)Math.Ceiling((double)result.Total / result.Size);
            return Ok(new
            {
                data = result.Items,
                paginacion = new { paginaActual = result.Page, totalPaginas = totalPages, totalUsuarios = result.Total }
            });
        }

        [HttpGet("commerce")]
        public async Task<ActionResult<object>> GetAllCommerce([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
        {
            var result = await _mediator.Send(new GetAllUsersQuery(page, pageSize, "Commerce"));
            var totalPages = (int)Math.Ceiling((double)result.Total / result.Size);
            return Ok(new { data = result.Items, paginacion = new { paginaActual = result.Page, totalPaginas = totalPages, totalUsuarios = result.Total } });
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<UserResponseDto>> GetById(string id)
        {
            var result = await _mediator.Send(new GetUserByIdQuery(id));
            if (result == null) return NotFound();
            return Ok(result);
        }

        [HttpPost]
        public async Task<ActionResult<UserResponseDto>> Create([FromBody] UserCreateRequestDto req)
        {
            try
            {
                var created = await _mediator.Send(new CreateUserCommand(req));
                return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
            }
            catch (InvalidOperationException ex)
            {
                if (ex.Message.Contains("ya existe", StringComparison.OrdinalIgnoreCase)) return Conflict(ex.Message);
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("commerce/{commerceId}")]
        public async Task<ActionResult<UserResponseDto>> CreateCommerce(string commerceId, [FromBody] UserCreateRequestDto req)
        {
            try
            {
                req.Role = "Commerce";
                req.CommerceId = commerceId;
                var created = await _mediator.Send(new CreateUserCommand(req));
                return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
            }
            catch (InvalidOperationException ex)
            {
                if (ex.Message.Contains("ya existe", StringComparison.OrdinalIgnoreCase)) return Conflict(ex.Message);
                if (ex.Message.Contains("no encontrado", StringComparison.OrdinalIgnoreCase)) return NotFound(ex.Message);
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> Update(string id, [FromBody] UserUpdateRequestDto req)
        {
            try
            {
                await _mediator.Send(new UpdateUserCommand(id, req));
                return NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPatch("{id}/status")]
        public async Task<ActionResult> ChangeStatus(string id, [FromBody] ChangeUserStatusRequestDto body)
        {
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!string.IsNullOrEmpty(currentUserId) && currentUserId == id)
            {
                return Forbid();
            }

            try
            {
                await _mediator.Send(new ChangeUserStatusCommand(id, body.Status));
                return NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
