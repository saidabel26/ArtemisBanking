using System.Security.Claims;
using System.Threading.Tasks;
using ArtemisBanking.Core.Application.Dtos;
using ArtemisBanking.Core.Application.Dtos.Common;
using ArtemisBanking.Core.Application.Features.Users.Commands.Create;
using ArtemisBanking.Core.Application.Features.Users.Commands.Update;
using ArtemisBanking.Core.Application.Features.Users.Commands.Delete;
using ArtemisBanking.Core.Application.Features.Users.Queries.GetAll;
using ArtemisBanking.Core.Application.Features.Users.Queries.GetById;
using ArtemisBanking.Core.Application.ViewModels.Admin.Users;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ArtemisBanking.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminUsersController : Controller
    {
        private readonly IMediator _mediator;
        public AdminUsersController(IMediator mediator) { _mediator = mediator; }

        [HttpGet]
        public async Task<IActionResult> Index(int page = 1, int size = 20, string? role = null)
        {
            var result = await _mediator.Send(new GetAllUsersQuery(page, size, role));
            return View(result);
        }

        [HttpGet]
        public IActionResult Create() => View(new UserCreateViewModel());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(UserCreateViewModel model)
        {
            if (!ModelState.IsValid) return View(model);
            var dto = new UserCreateRequestDto
            {
                UserName = model.UserName,
                Email = model.Email,
                FirstName = model.FirstName,
                LastName = model.LastName,
                Cedula = model.Cedula,
                Role = model.Role,
                Password = model.Password,
                ConfirmPassword = model.ConfirmPassword,
                InitialAmount = model.Role == "Client" ? model.InitialAmount ?? 0 : null,
                BaseUrl = string.Concat(Request.Scheme, "://", Request.Host.ToUriComponent())
            };
            try
            {
                _ = await _mediator.Send(new CreateUserCommand(dto));
                TempData["Message"] = "Usuario creado. Se envió email de activación.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(model);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Edit(string id)
        {
            var u = await _mediator.Send(new GetUserByIdQuery(id));
            if (u == null) { TempData["Error"] = "Usuario no encontrado"; return RedirectToAction(nameof(Index)); }
            var vm = new UserEditViewModel
            {
                Id = u.Id,
                Email = u.Email,
                FirstName = u.FirstName,
                LastName = u.LastName,
                Cedula = u.Cedula,
                Active = u.Active
            };
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(UserEditViewModel model)
        {
            if (!ModelState.IsValid) return View(model);
            var dto = new UserUpdateRequestDto
            {
                Email = model.Email,
                FirstName = model.FirstName,
                LastName = model.LastName,
                Cedula = model.Cedula,
                Active = model.Active,
                AdditionalAmount = model.AdditionalAmount
            };
            try
            {
                await _mediator.Send(new UpdateUserCommand(model.Id, dto));
                TempData["Message"] = "Usuario actualizado";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(model);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Toggle(string id)
        {
            var u = await _mediator.Send(new GetUserByIdQuery(id));
            if (u == null) { TempData["Error"] = "Usuario no encontrado"; return RedirectToAction(nameof(Index)); }
            ViewBag.UserId = u.Id;
            ViewBag.UserName = u.UserName;
            ViewBag.Active = u.Active;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Toggle(string id, bool active)
        {
            var currentId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!string.IsNullOrWhiteSpace(currentId) && id == currentId)
            {
                TempData["Error"] = "No puede cambiar su propio estado.";
                return RedirectToAction(nameof(Index));
            }
            await _mediator.Send(new ChangeUserStatusCommand(id, active));
            TempData["Message"] = "Estado actualizado";
            return RedirectToAction(nameof(Index));
        }
    }
}
