using System.Security.Claims;
using System.Threading.Tasks;
using ArtemisBanking.Core.Application.Features.CreditCards.Queries.GetPaged;
using ArtemisBanking.Core.Application.Features.CreditCards.Queries.GetByNumber;
using ArtemisBanking.Core.Application.Features.CreditCards.Commands.Issue;
using ArtemisBanking.Core.Application.Features.CreditCards.Commands.UpdateLimit;
using ArtemisBanking.Core.Application.Features.CreditCards.Commands.Cancel;
using ArtemisBanking.Core.Application.Dtos;
using ArtemisBanking.Core.Application.Dtos.Common;
using ArtemisBanking.Core.Application.Features.Users.Queries.GetAll;
using ArtemisBanking.Core.Application.Interfaces;
using ArtemisBanking.Core.Application.ViewModels.Admin.CreditCards;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ArtemisBanking.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminCreditCardsController : Controller
    {
        private readonly IMediator _mediator;
        private readonly IRiskAssessmentService _risk;
        
        public AdminCreditCardsController(IMediator mediator, IRiskAssessmentService risk) 
        { 
            _mediator = mediator;
            _risk = risk;
        }

        [HttpGet]
        public async Task<IActionResult> Index(int page = 1, int size = 20, string? estado = null, string? cedula = null)
        {
            var result = await _mediator.Send(new GetCreditCardsPagedQuery(page, size, cedula, estado));
            ViewBag.Page = page;
            ViewBag.Estado = estado;
            ViewBag.Cedula = cedula;
            return View(result);
        }

        [HttpGet]
        public async Task<IActionResult> SelectClient(int page = 1, int size = 10, string? cedula = null)
        {
            var users = await _mediator.Send(new GetAllUsersQuery(page, size, "Client", cedula));
            

            var averageDebt = await _risk.GetAverageClientDebtAsync();
            ViewBag.AverageDebt = averageDebt;
            ViewBag.Cedula = cedula;
            
            return View(users);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AssignFromClient(string clientId)
        {
            if (string.IsNullOrWhiteSpace(clientId)) return RedirectToAction(nameof(SelectClient));
            var vm = new CreditCardAssignViewModel { Step = 2, ClientId = clientId };
            return View("Assign", vm);
        }

        [HttpGet]
        public IActionResult Assign()
        {
            return View(new CreditCardAssignViewModel { Step = 1 });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AssignStep2(CreditCardAssignViewModel model)
        {
            if (string.IsNullOrWhiteSpace(model.ClientId))
            {
                ModelState.AddModelError(string.Empty, "Seleccione un cliente");
                model.Step = 1;
                return View("Assign", model);
            }
            model.Step = 2;
            return View("Assign", model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AssignFinalize(CreditCardAssignViewModel model)
        {
            model.Step = 2;
            if (model.Limit <= 0 || string.IsNullOrWhiteSpace(model.ClientId))
            {
                ModelState.AddModelError(string.Empty, "Datos inválidos");
                return View("Assign", model);
            }
            var adminId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
            try
            {
                var card = await _mediator.Send(new IssueCreditCardCommand(model.ClientId, model.Limit, adminId, CvcPlain: string.Empty));
                TempData["Message"] = $"Tarjeta emitida: {card.Number}";
                return RedirectToAction(nameof(Assign));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View("Assign", model);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Details(string number)
        {
            var card = await _mediator.Send(new GetCreditCardByNumberQuery(number));
            if (card == null) { TempData["Error"] = "Tarjeta no encontrada"; return RedirectToAction(nameof(Index)); }
            return View(card);
        }

        [HttpGet]
        public IActionResult EditLimit(string number) => View(new CreditCardEditLimitViewModel { Number = number });

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditLimit(CreditCardEditLimitViewModel model)
        {
            if (model.NewLimit <= 0)
            {
                ModelState.AddModelError(string.Empty, "Límite inválido");
                return View(model);
            }
            await _mediator.Send(new UpdateCreditCardLimitCommand(model.Number, model.NewLimit));
            TempData["Message"] = "Límite actualizado";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Cancel(string number) => View(new CreditCardCancelViewModel { Number = number });

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(CreditCardCancelViewModel model)
        {
            await _mediator.Send(new CancelCreditCardCommand(model.Number));
            TempData["Message"] = "Tarjeta cancelada";
            return RedirectToAction(nameof(Index));
        }
    }
}
