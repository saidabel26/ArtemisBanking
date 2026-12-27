using ArtemisBanking.Core.Application;
using System.Security.Claims;
using System.Threading.Tasks;
using ArtemisBanking.Core.Application.Features.SavingsAccounts.Commands.Transfer;
using ArtemisBanking.Core.Application.Features.Beneficiaries.Commands.Transfer;
using ArtemisBanking.Core.Application.Features.Beneficiaries.Commands.Add;
using ArtemisBanking.Core.Application.Features.Beneficiaries.Commands.Remove;
using ArtemisBanking.Core.Application.Features.Beneficiaries.Queries.GetAll;
using ArtemisBanking.Core.Application.Features.SavingsAccounts.Queries.GetBasicInfo;
using ArtemisBanking.Core.Application.ViewModels.Client.Transfers;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ArtemisBanking.Controllers
{
    [TypeFilter(typeof(ConfirmationFilter))]
    [Authorize(Roles = "Client")]
    [TypeFilter(typeof(ClientProductsFilter))]
    public class ClientTransfersController : Controller
    {
        private Operator Actor => new(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty);
        private readonly IMediator _mediator;
        public ClientTransfersController(IMediator mediator) { _mediator = mediator; }
        private string UserId() => User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;

        [HttpGet] public IActionResult Internal() => View(new InternalTransferViewModel());

        [HttpPost] [ValidateAntiForgeryToken]
        public IActionResult Internal(InternalTransferViewModel model)
        {
            if (!ModelState.IsValid) return View(model);
            try { return RedirectToAction(nameof(InternalConfirm), new { from = model.From, to = model.To, amount = model.Amount }); }
            catch (Exception ex) { ModelState.AddModelError(string.Empty, OperationError.Message(ex)); return View(model); }
        }

        [HttpGet]
        public async Task<IActionResult> InternalConfirm(string from, string to, decimal amount)
        {
            var origin = await _mediator.Send(new GetAccountBasicInfoQuery(from));
            if (!ModelState.IsValid || origin?.UserId != UserId() || origin.Status != "Activa" || amount <= 0 ||
                decimal.Round(amount, 2) != amount || from == to)
            {
                TempData["Error"] = "Revisa la cuenta de origen, el destino y el monto.";
                return RedirectToAction(nameof(Internal));
            }
            var toInfo = await _mediator.Send(new GetAccountBasicInfoQuery(to));
            if (toInfo?.Status != "Activa" || toInfo.UserId != UserId()) { TempData["Error"] = "Cuenta destino inválida"; return RedirectToAction(nameof(Internal)); }
            ViewBag.From = from; ViewBag.To = to; ViewBag.Amount = amount; ViewBag.ToOwner = $"{toInfo.OwnerFirstName} {toInfo.OwnerLastName}";
            return View();
        }

        [HttpPost] [ValidateAntiForgeryToken]
        public async Task<IActionResult> InternalConfirmPost(string from, string to, decimal amount, string decision)
        {
            if (decision != "confirm") return RedirectToAction("Index", "ClientHome");
            try { await _mediator.Send(new TransferBetweenAccountsCommand(from, to, amount, Actor)); TempData["Message"] = "Transferencia realizada"; return RedirectToAction("Index", "ClientHome"); }
            catch (Exception ex) { TempData["Error"] = OperationError.Message(ex); return RedirectToAction(nameof(Internal)); }
        }

        [HttpGet] public IActionResult Express() => View(new ExpressTransferViewModel());

        [HttpPost] [ValidateAntiForgeryToken]
        public IActionResult Express(ExpressTransferViewModel model)
        {
            if (!ModelState.IsValid) return View(model);
            try { return RedirectToAction(nameof(ExpressConfirm), new { from = model.From, to = model.To, amount = model.Amount }); }
            catch (Exception ex) { ModelState.AddModelError(string.Empty, OperationError.Message(ex)); return View(model); }
        }

        [HttpGet]
        public async Task<IActionResult> ExpressConfirm(string from, string to, decimal amount)
        {
            var origin = await _mediator.Send(new GetAccountBasicInfoQuery(from));
            if (!ModelState.IsValid || origin?.UserId != UserId() || origin.Status != "Activa" || amount <= 0 ||
                decimal.Round(amount, 2) != amount || from == to)
            {
                TempData["Error"] = "Revisa la cuenta de origen, el destino y el monto.";
                return RedirectToAction(nameof(Express));
            }
            var toInfo = await _mediator.Send(new GetAccountBasicInfoQuery(to));
            if (toInfo?.Status != "Activa") { TempData["Error"] = "Cuenta destino inválida"; return RedirectToAction(nameof(Express)); }
            ViewBag.From = from; ViewBag.To = to; ViewBag.Amount = amount; ViewBag.ToOwner = $"{toInfo.OwnerFirstName} {toInfo.OwnerLastName}";
            return View();
        }

        [HttpPost] [ValidateAntiForgeryToken]
        public async Task<IActionResult> ExpressConfirmPost(string from, string to, decimal amount, string decision)
        {
            if (decision != "confirm") return RedirectToAction("Index", "ClientHome");
            try { await _mediator.Send(new TransferBetweenAccountsWithEmailsCommand(from, to, amount, Actor)); TempData["Message"] = "Transferencia express realizada"; return RedirectToAction("Index", "ClientHome"); }
            catch (Exception ex) { TempData["Error"] = OperationError.Message(ex); return RedirectToAction(nameof(Express)); }
        }

        [HttpGet] public async Task<IActionResult> Beneficiaries()
        {
            var items = await _mediator.Send(new GetBeneficiariesQuery(UserId()));
            return View(items);
        }

        [HttpGet] public IActionResult NewBeneficiary() => View(new NewBeneficiaryViewModel());

        [HttpPost] [ValidateAntiForgeryToken]
        public async Task<IActionResult> NewBeneficiary(NewBeneficiaryViewModel model)
        {
            if (!ModelState.IsValid) return View(model);
            try { await _mediator.Send(new AddBeneficiaryCommand(UserId(), model.AccountNumberDestino)); TempData["Message"] = "Beneficiario agregado"; return RedirectToAction(nameof(Beneficiaries)); }
            catch (Exception ex) { ModelState.AddModelError(string.Empty, OperationError.Message(ex)); return View(model); }
        }

        [HttpGet] public IActionResult TransferToBeneficiary() => View(new BeneficiaryTransferViewModel());

        [HttpPost] [ValidateAntiForgeryToken]
        public IActionResult TransferToBeneficiary(BeneficiaryTransferViewModel model)
        {
            if (!ModelState.IsValid) return View(model);
            try { return RedirectToAction(nameof(TransferToBeneficiaryConfirm), new { from = model.From, beneficiary = model.Beneficiary, amount = model.Amount }); }
            catch (Exception ex) { ModelState.AddModelError(string.Empty, OperationError.Message(ex)); return View(model); }
        }

        [HttpGet]
        public async Task<IActionResult> TransferToBeneficiaryConfirm(string from, string beneficiary, decimal amount)
        {
            var origin = await _mediator.Send(new GetAccountBasicInfoQuery(from));
            if (!ModelState.IsValid || origin?.UserId != UserId() || origin.Status != "Activa" || amount <= 0 ||
                decimal.Round(amount, 2) != amount || from == beneficiary)
            {
                TempData["Error"] = "Revisa la cuenta de origen, el destino y el monto.";
                return RedirectToAction(nameof(TransferToBeneficiary));
            }
            var recipients = await _mediator.Send(new GetBeneficiariesQuery(UserId()));
            if (!recipients.Any(b => b.AccountNumberDestino == beneficiary)) return NotFound();
            var toInfo = await _mediator.Send(new GetAccountBasicInfoQuery(beneficiary));
            if (toInfo?.Status != "Activa") { TempData["Error"] = "Cuenta de beneficiario inválida"; return RedirectToAction(nameof(TransferToBeneficiary)); }
            ViewBag.From = from; ViewBag.To = beneficiary; ViewBag.Amount = amount; ViewBag.ToOwner = $"{toInfo.OwnerFirstName} {toInfo.OwnerLastName}";
            return View();
        }

        [HttpPost] [ValidateAntiForgeryToken]
        public async Task<IActionResult> TransferToBeneficiaryConfirmPost(string from, string beneficiary, decimal amount, string decision)
        {
            if (decision != "confirm") return RedirectToAction("Index", "ClientHome");
            try
            {
                await _mediator.Send(new TransferToBeneficiaryCommand(UserId(), from, beneficiary, amount));
                TempData["Message"] = "Transferencia realizada";

                return RedirectToAction("Index", "ClientHome");
            }
            catch (Exception ex) { TempData["Error"] = OperationError.Message(ex); return RedirectToAction(nameof(TransferToBeneficiary)); }
        }

        [HttpGet] public IActionResult RemoveBeneficiary(string accountNumber) => View(new RemoveBeneficiaryViewModel { AccountNumber = accountNumber });

        [HttpPost] [ValidateAntiForgeryToken]
        public async Task<IActionResult> RemoveBeneficiary(RemoveBeneficiaryViewModel model)
        {
            if (!ModelState.IsValid) return View(model);
            try { await _mediator.Send(new RemoveBeneficiaryCommand(UserId(), model.AccountNumber)); }
            catch (KeyNotFoundException) { return NotFound(); }
            TempData["Message"] = "Beneficiario eliminado";
            return RedirectToAction(nameof(Beneficiaries));
        }
    }
}
