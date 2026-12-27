using System.Threading.Tasks;
using ArtemisBanking.Core.Application.Features.SavingsAccounts.Queries.GetPaged;
using ArtemisBanking.Core.Application.Features.SavingsAccounts.Commands.CreateSecondary;
using ArtemisBanking.Core.Application.Features.SavingsAccounts.Commands.CancelSecondary;
using ArtemisBanking.Core.Application.Features.SavingsAccounts.Queries.GetTransactions;
using ArtemisBanking.Core.Application.Features.Users.Queries.GetAll;
using ArtemisBanking.Core.Application.Dtos;
using ArtemisBanking.Core.Application.Dtos.Common;
using ArtemisBanking.Core.Application.Interfaces;
using ArtemisBanking.Core.Application.ViewModels.Admin.SavingsAccounts;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ArtemisBanking.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminSavingsAccountsController : Controller
    {
        private readonly IMediator _mediator;
        private readonly IRiskAssessmentService _risk;
        
        public AdminSavingsAccountsController(IMediator mediator, IRiskAssessmentService risk) 
        { 
            _mediator = mediator;
            _risk = risk;
        }

        [HttpGet]
        public async Task<IActionResult> Index(int page = 1, int size = 20, string? cedula = null, string? estado = null, string? tipo = null)
        {
            var result = await _mediator.Send(new GetSavingsAccountsPagedQuery(page, size, cedula, estado, tipo));
            ViewBag.Page = page; ViewBag.Size = size; ViewBag.Cedula = cedula; ViewBag.Estado = estado; ViewBag.Tipo = tipo;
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
            var vm = new SavingsAccountAssignViewModel { Step = 2, UserId = clientId };
            return View("Assign", vm);
        }

        [HttpGet]
        public IActionResult Assign() => View(new SavingsAccountAssignViewModel { Step = 1 });

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AssignStep2(SavingsAccountAssignViewModel model)
        {
            if (string.IsNullOrWhiteSpace(model.UserId)) { ModelState.AddModelError(string.Empty, "Seleccione un usuario"); model.Step = 1; return View("Assign", model); }
            model.Step = 2; return View("Assign", model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AssignFinalize(SavingsAccountAssignViewModel model)
        {
            model.Step = 2;
            if (string.IsNullOrWhiteSpace(model.UserId)) { ModelState.AddModelError(string.Empty, "Usuario inválido"); return View("Assign", model); }
            try
            {
                var account = await _mediator.Send(new CreateSecondaryAccountCommand(model.UserId));
                TempData["Message"] = $"Cuenta secundaria creada: {account.Number}";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message); return View("Assign", model);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Details(string number)
        {
            var transactions = await _mediator.Send(new GetAccountTransactionsQuery(number));
            var vm = new SavingsAccountDetailsViewModel { Number = number, Transactions = transactions };
            return View(vm);
        }

        [HttpGet]
        public IActionResult Cancel(string number) => View(new SavingsAccountCancelViewModel { Number = number });

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(SavingsAccountCancelViewModel model)
        {
            await _mediator.Send(new CancelSecondaryAccountCommand(model.Number));
            TempData["Message"] = "Cuenta secundaria cancelada";
            return RedirectToAction(nameof(Index));
        }
    }
}
