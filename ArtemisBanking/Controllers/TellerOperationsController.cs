using ArtemisBanking.Core.Application.Features.SavingsAccounts.Commands.Transfer;
using ArtemisBanking.Core.Application.ViewModels.Client.Transfers;
using ArtemisBanking.Core.Application;
using System.Threading.Tasks;
using ArtemisBanking.Core.Application.Features.SavingsAccounts.Commands.Deposit;
using ArtemisBanking.Core.Application.Features.SavingsAccounts.Commands.Withdraw;
using ArtemisBanking.Core.Application.Features.CreditCards.Commands.PayFromSavings;
using ArtemisBanking.Core.Application.Features.Loans.Commands.Pay;
using ArtemisBanking.Core.Application.Features.SavingsAccounts.Queries.GetBasicInfo;
using ArtemisBanking.Core.Application.ViewModels.Teller;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using ArtemisBanking.Core.Domain.Interfaces;
using ArtemisBanking.Core.Domain.Entities;

namespace ArtemisBanking.Controllers
{
    [TypeFilter(typeof(ConfirmationFilter))]
    [Authorize(Roles = "Teller")]
    public class TellerOperationsController : Controller
    {
        private Operator Actor => new(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty, IsTeller: true);
        private readonly IMediator _mediator;
        private readonly ITellerOperationLogRepository _tellerLogs;
        public TellerOperationsController(IMediator mediator, ITellerOperationLogRepository tellerLogs )
        { _mediator = mediator; _tellerLogs = tellerLogs; }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var tellerId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
            var today = DateTime.UtcNow.Date;
            ViewBag.TransaccionesHoy = await _tellerLogs.CountByTellerAndDateAsync(tellerId, today);
            ViewBag.PagosHoy = await _tellerLogs.CountByTellerAndDateAsync(tellerId, today, "PAGO");
            ViewBag.DepositosHoy = await _tellerLogs.CountByTellerAndDateAsync(tellerId, today, "DEPOSITO");
            ViewBag.RetirosHoy = await _tellerLogs.CountByTellerAndDateAsync(tellerId, today, "RETIRO");
            return View();
        }

        [HttpGet] public IActionResult Deposit() => View(new DepositViewModel());
        [HttpPost] [ValidateAntiForgeryToken]
        public IActionResult Deposit(DepositViewModel model)
        {
            if (!ModelState.IsValid) return View(model);
            return RedirectToAction(nameof(DepositConfirm), new { account = model.Account, amount = model.Amount });
        }
        [HttpGet]
        public async Task<IActionResult> DepositConfirm(string account, decimal amount)
        {
            var acc = await _mediator.Send(new GetAccountBasicInfoQuery(account));
            if (acc == null) { TempData["Error"] = "Cuenta destino inválida"; return RedirectToAction(nameof(Deposit)); }
            ViewBag.Account = account; ViewBag.Amount = amount; ViewBag.Owner = $"{acc.OwnerFirstName} {acc.OwnerLastName}";
            return View();
        }
        [HttpPost] [ValidateAntiForgeryToken]
        public async Task<IActionResult> DepositConfirmPost(string account, decimal amount, string decision)
        {
            if (decision != "confirm") return RedirectToAction(nameof(Index));
            try {
                await LogAsync("DEPOSITO", amount);
                await _mediator.Send(new DepositToAccountCommand(account, amount));
                TempData["Message"] = "Depósito aplicado"; return RedirectToAction(nameof(Index)); }
            catch (Exception ex) { TempData["Error"] = OperationError.Message(ex); return RedirectToAction(nameof(Deposit)); }
        }

        [HttpGet] public IActionResult Withdraw() => View(new WithdrawViewModel());
        [HttpPost] [ValidateAntiForgeryToken]
        public IActionResult Withdraw(WithdrawViewModel model)
        {
            if (!ModelState.IsValid) return View(model);
            return RedirectToAction(nameof(WithdrawConfirm), new { account = model.Account, amount = model.Amount });
        }
        [HttpGet]
        public async Task<IActionResult> WithdrawConfirm(string account, decimal amount)
        {
            var acc = await _mediator.Send(new GetAccountBasicInfoQuery(account));
            if (acc == null) { TempData["Error"] = "Cuenta origen inválida"; return RedirectToAction(nameof(Withdraw)); }
            ViewBag.Account = account; ViewBag.Amount = amount; ViewBag.Owner = $"{acc.OwnerFirstName} {acc.OwnerLastName}";
            return View();
        }
        [HttpPost] [ValidateAntiForgeryToken]
        public async Task<IActionResult> WithdrawConfirmPost(string account, decimal amount, string decision)
        {
            if (decision != "confirm") return RedirectToAction(nameof(Index));
            try { await LogAsync("RETIRO", amount);
                await _mediator.Send(new WithdrawFromAccountCommand(account, amount)); TempData["Message"] = "Retiro aplicado"; return RedirectToAction(nameof(Index)); }
            catch (Exception ex) { TempData["Error"] = OperationError.Message(ex); return RedirectToAction(nameof(Withdraw)); }
        }

        [HttpGet] public IActionResult PayCreditCard() => View(new PayCreditCardViewModel());
        [HttpPost] [ValidateAntiForgeryToken]
        public IActionResult PayCreditCard(PayCreditCardViewModel model)
        {
            if (!ModelState.IsValid) return View(model);
            return RedirectToAction(nameof(PayCreditCardConfirm), new { fromAccount = model.FromAccount, cardNumber = model.CardNumber, amount = model.Amount });
        }
        [HttpGet]
        public async Task<IActionResult> PayCreditCardConfirm(string fromAccount, string cardNumber, decimal amount)
        {
            var acc = await _mediator.Send(new GetAccountBasicInfoQuery(fromAccount));
            if (acc == null) { TempData["Error"] = "Cuenta origen inválida"; return RedirectToAction(nameof(PayCreditCard)); }
            ViewBag.FromAccount = fromAccount; ViewBag.CardNumber = cardNumber; ViewBag.Amount = amount; ViewBag.Owner = $"{acc.OwnerFirstName} {acc.OwnerLastName}";
            return View();
        }
        [HttpPost] [ValidateAntiForgeryToken]
        public async Task<IActionResult> PayCreditCardConfirmPost(string fromAccount, string cardNumber, decimal amount, string decision)
        {
            if (decision != "confirm") return RedirectToAction(nameof(Index));
            try { await LogAsync("PAGO", amount);
                await _mediator.Send(new PayCreditCardFromSavingsCommand(fromAccount, cardNumber, amount, Actor)); TempData["Message"] = "Pago aplicado"; return RedirectToAction(nameof(Index)); }
            catch (Exception ex) { TempData["Error"] = OperationError.Message(ex); return RedirectToAction(nameof(PayCreditCard)); }
        }

        [HttpGet] public IActionResult PayLoan() => View(new PayLoanViewModel());
        [HttpPost] [ValidateAntiForgeryToken]
        public IActionResult PayLoan(PayLoanViewModel model)
        {
            if (!ModelState.IsValid) return View(model);
            return RedirectToAction(nameof(PayLoanConfirm), new { fromAccount = model.FromAccount, loanNumber = model.LoanNumber, amount = model.Amount });
        }
        [HttpGet]
        public async Task<IActionResult> PayLoanConfirm(string fromAccount, string loanNumber, decimal amount)
        {
            var acc = await _mediator.Send(new GetAccountBasicInfoQuery(fromAccount));
            if (acc == null) { TempData["Error"] = "Cuenta origen inválida"; return RedirectToAction(nameof(PayLoan)); }
            ViewBag.FromAccount = fromAccount; ViewBag.LoanNumber = loanNumber; ViewBag.Amount = amount; ViewBag.Owner = $"{acc.OwnerFirstName} {acc.OwnerLastName}";
            return View();
        }
        [HttpPost] [ValidateAntiForgeryToken]
        public async Task<IActionResult> PayLoanConfirmPost(string fromAccount, string loanNumber, decimal amount, string decision)
        {
            if (decision != "confirm") return RedirectToAction(nameof(Index));
            try { await LogAsync("PAGO", amount);
                await _mediator.Send(new PayLoanFromSavingsCommand(fromAccount, loanNumber, amount, Actor)); TempData["Message"] = "Pago aplicado"; return RedirectToAction(nameof(Index)); }
            catch (Exception ex) { TempData["Error"] = OperationError.Message(ex); return RedirectToAction(nameof(PayLoan)); }
        }

        [HttpGet]
        public IActionResult Transfer() => View(new ExpressTransferViewModel());

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Transfer(ExpressTransferViewModel model)
        {
            if (!ModelState.IsValid) return View(model);
            var from = await _mediator.Send(new GetAccountBasicInfoQuery(model.From));
            var to = await _mediator.Send(new GetAccountBasicInfoQuery(model.To));
            if (from?.Status != "Activa" || to?.Status != "Activa" || from.Number == to.Number)
                ModelState.AddModelError("", "Selecciona dos cuentas activas distintas.");
            else if ((await _mediator.Send(new GetAccountBalance(model.From))) < model.Amount)
                ModelState.AddModelError("", "Fondos insuficientes.");
            if (!ModelState.IsValid) return View(model);
            ViewBag.From = model.From;
            ViewBag.To = model.To;
            ViewBag.Amount = model.Amount;
            ViewBag.ToOwner = $"{to!.OwnerFirstName} {to.OwnerLastName}";
            ViewBag.FromOwner = $"{from!.OwnerFirstName} {from.OwnerLastName}";
            return View("TransferConfirm");
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> TransferConfirmPost(string from, string to, decimal amount, string decision)
        {
            if (decision != "confirm") return RedirectToAction(nameof(Index));
            try
            {
                await LogAsync("TRANSFERENCIA", amount);
                await _mediator.Send(new TransferBetweenAccountsWithEmailsCommand(from, to, amount, Actor));
                TempData["Message"] = "Transferencia realizada";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["Error"] = OperationError.Message(ex);
                return RedirectToAction(nameof(Transfer));
            }
        }

        private async Task LogAsync(string tipo, decimal monto)
        {
            var tellerId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
            if (string.IsNullOrWhiteSpace(tellerId)) return;
            await _tellerLogs.AddAsync(new TellerOperationLog { TellerUserId = tellerId, TipoOperacion = tipo, Monto = monto });
            // La operación y su registro se guardan con la misma unidad de trabajo.
        }
    }
}
