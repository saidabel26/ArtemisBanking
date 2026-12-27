using ArtemisBanking.Core.Application;
using System.Security.Claims;
using System.Threading.Tasks;
using ArtemisBanking.Core.Application.Features.Loans.Commands.Pay;
using ArtemisBanking.Core.Application.Features.CreditCards.Commands.PayFromSavings;
using ArtemisBanking.Core.Application.Features.CreditCards.Commands.CashAdvance;
using ArtemisBanking.Core.Application.ViewModels.Client.Payments;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ArtemisBanking.Controllers
{
    [Authorize(Roles = "Client")]
    [TypeFilter(typeof(ClientProductsFilter))]
    public class ClientPaymentsController : Controller
    {
        private Operator Actor => new(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty);
        private readonly IMediator _mediator;
        public ClientPaymentsController(IMediator mediator) { _mediator = mediator; }

        [HttpGet] public IActionResult Loan() => View(new ClientPayLoanViewModel());
        [HttpPost] [ValidateAntiForgeryToken]
        public async Task<IActionResult> Loan(ClientPayLoanViewModel model)
        {
            if (!ModelState.IsValid) return View(model);
            try { await _mediator.Send(new PayLoanFromSavingsCommand(model.From, model.LoanNumber, model.Amount, Actor)); TempData["Message"] = "Pago aplicado"; return RedirectToAction("Index", "ClientHome"); }
            catch (Exception ex) { ModelState.AddModelError(string.Empty, OperationError.Message(ex)); return View(model); }
        }

        [HttpGet] public IActionResult CreditCard() => View(new ClientPayCreditCardViewModel());
        [HttpPost] [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreditCard(ClientPayCreditCardViewModel model)
        {
            if (!ModelState.IsValid) return View(model);
            try { await _mediator.Send(new PayCreditCardFromSavingsCommand(model.From, model.CardNumber, model.Amount, Actor)); TempData["Message"] = "Pago aplicado"; return RedirectToAction("Index", "ClientHome"); }
            catch (Exception ex) { ModelState.AddModelError(string.Empty, OperationError.Message(ex)); return View(model); }
        }

        [HttpGet] public IActionResult CashAdvance() => View(new CashAdvanceViewModel());
        [HttpPost] [ValidateAntiForgeryToken]
        public async Task<IActionResult> CashAdvance(CashAdvanceViewModel model)
        {
            if (!ModelState.IsValid) return View(model);
            try { await _mediator.Send(new CreditCardCashAdvanceCommand(model.CardNumber, model.Cvc, model.Amount, model.ToAccount, Actor)); TempData["Message"] = "Avance aplicado"; return RedirectToAction("Index", "ClientHome"); }
            catch (Exception ex) { ModelState.AddModelError(string.Empty, OperationError.Message(ex)); return View(model); }
        }
    }
}
