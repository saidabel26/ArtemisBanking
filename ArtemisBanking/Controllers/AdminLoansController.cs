using System.Security.Claims;
using System.Threading.Tasks;
using ArtemisBanking.Core.Application.Features.Loans.Commands.Assign;
using ArtemisBanking.Core.Application.Features.Loans.Commands.ChangeRate;
using ArtemisBanking.Core.Application.Features.Loans.Queries.GetByNumber;
using ArtemisBanking.Core.Application.Features.Loans.Queries.GetPaged;
using ArtemisBanking.Core.Application.Dtos;
using ArtemisBanking.Core.Application.ViewModels.Admin.Loans;
using ArtemisBanking.Core.Application.Features.Users.Queries.GetAll;
using ArtemisBanking.Core.Application.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ArtemisBanking.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminLoansController : Controller
    {
        private readonly IMediator _mediator;
        private readonly IRiskAssessmentService _risk;
        
        public AdminLoansController(IMediator mediator, IRiskAssessmentService risk) 
        { 
            _mediator = mediator;
            _risk = risk;
        }

        [HttpGet]
        public async Task<IActionResult> Index(int page = 1, int size = 20, string? estado = null, string? cedula = null)
        {
            var (items, p, s, total) = await _mediator.Send(new GetLoansPagedQuery(page, size, estado, cedula));
            ViewBag.Page = p; ViewBag.Size = s; ViewBag.Total = total; ViewBag.Estado = estado; ViewBag.Cedula = cedula;
            return View(items);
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
            var vm = new LoanAssignViewModel { Step = 2, ClientId = clientId };
            return View("Assign", vm);
        }

        [HttpGet]
        public IActionResult AssignStep1() => View("Assign", new LoanAssignViewModel { Step = 1 });

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AssignStep2(LoanAssignViewModel model)
        {
            if (string.IsNullOrWhiteSpace(model.ClientId))
            {
                ModelState.AddModelError(string.Empty, "Seleccione un cliente válido");
                model.Step = 1;
                return View("Assign", model);
            }
            model.Step = 2;
            return View("Assign", model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AssignFinalize(LoanAssignViewModel model, string? decision = null)
        {
            model.Step = 2;
            if (model.Capital <= 0 || model.AnnualInterest <= 0 || model.TermMonths <= 0 || string.IsNullOrWhiteSpace(model.ClientId))
            {
                ModelState.AddModelError(string.Empty, "Datos inválidos");
                return View("Assign", model);
            }
            var adminId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
            try
            {
                var force = string.Equals(decision, "force", StringComparison.OrdinalIgnoreCase);
                var loan = await _mediator.Send(new AssignLoanCommand(model.ClientId, model.Capital, model.AnnualInterest, model.TermMonths, adminId, force));
                TempData["Message"] = $"Préstamo asignado: {loan.Number}";
                return RedirectToAction(nameof(Details), new { number = loan.Number });
            }
            catch (InvalidOperationException ex) when (ex.Message.Contains("alto riesgo", StringComparison.OrdinalIgnoreCase) || ex.Message.Contains("riesgo", StringComparison.OrdinalIgnoreCase))
            {
                ViewBag.Warning = ex.Message.Contains("superará", StringComparison.OrdinalIgnoreCase)
                    ? "Asignar este préstamo convertirá al cliente en un cliente de alto riesgo, ya que su deuda superará el umbral promedio del sistema."
                    : "Este cliente se considera de alto riesgo, ya que su deuda actual supera el promedio del sistema.";
                ViewBag.ClientId = model.ClientId;
                return View("AssignRiskWarning", model);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View("Assign", model);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmHighRisk(LoanAssignViewModel model)
        {
            var adminId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
            var loan = await _mediator.Send(new AssignLoanCommand(model.ClientId, model.Capital, model.AnnualInterest, model.TermMonths, adminId, true));
            TempData["Message"] = $"Préstamo asignado: {loan.Number}";
            return RedirectToAction(nameof(Details), new { number = loan.Number });
        }

        [HttpGet]
        public async Task<IActionResult> Details(string number)
        {
            var loan = await _mediator.Send(new GetLoanByNumberQuery(number));
            if (loan == null) { TempData["Error"] = "Préstamo no encontrado"; return RedirectToAction(nameof(Index)); }
            return View(loan);
        }

        [HttpGet]
        public IActionResult EditRate(string number)
        {
            return View(new LoanEditRateViewModel { Number = number });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditRate(LoanEditRateViewModel model)
        {
            if (model.NewAnnualRate <= 0)
            {
                ModelState.AddModelError(string.Empty, "Tasa inválida");
                return View(model);
            }
            await _mediator.Send(new ChangeLoanRateCommand(model.Number, model.NewAnnualRate));
            TempData["Message"] = "Tasa actualizada";
            return RedirectToAction(nameof(Details), new { number = model.Number });
        }
    }
}
