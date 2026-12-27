using System.Threading.Tasks;
using ArtemisBanking.Core.Application.Dtos;
using ArtemisBanking.Core.Application.Interfaces;
using ArtemisBanking.Core.Application.ViewModels.Auth;
using ArtemisBanking.Infrastructure.Identity.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ArtemisBanking.Controllers
{
    public class AccountController : Controller
    {
        private readonly IAccountServiceForWebApp _webAppAccount;
        private readonly AccountServiceForWebAPI _apiAccount;
        private readonly IIdentityService _identity;

        public AccountController(IAccountServiceForWebApp webAppAccount, AccountServiceForWebAPI apiAccount, IIdentityService identity)
        {
            _webAppAccount = webAppAccount;
            _apiAccount = apiAccount;
            _identity = identity;
        }

        [AllowAnonymous]
        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            if (User?.Identity?.IsAuthenticated == true)
            {
                return RedirectToRoleHome(returnUrl);
            }
            return View(new LoginViewModel { ReturnUrl = returnUrl });
        }

        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid) return View(model);
            var dto = new LoginDto(model.UserName, model.Password);
            var result = await _webAppAccount.AuthenticateAsync(dto);
            if (result.HasError)
            {
                foreach (var e in result.Errors) ModelState.AddModelError(string.Empty, e);
                return View(model);
            }
            return RedirectToRoleHome(model.ReturnUrl);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _webAppAccount.SignOutAsync();
            TempData["Message"] = "Sesión cerrada";
            return RedirectToAction(nameof(Login));
        }

        [AllowAnonymous]
        [HttpGet]
        public IActionResult RequestReset()
        {
            return View(new RequestResetViewModel());
        }

        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RequestReset(RequestResetViewModel model)
        {
            if (!ModelState.IsValid) return View(model);
            var (ok, error) = await _apiAccount.SendResetTokenAsync(model.UserName);
            if (!ok)
            {
                ModelState.AddModelError(string.Empty, error);
                return View(model);
            }
            TempData["Message"] = "Se envió un token de reseteo a su correo";
            return RedirectToAction(nameof(ResetPassword));
        }

        [AllowAnonymous]
        [HttpGet]
        public IActionResult ResetPassword()
        {
            return View(new ResetPasswordViewModel());
        }

        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            // Permitir que el campo "ID de usuario" reciba ID o nombre de usuario
            var userId = model.UserId?.Trim();
            if (string.IsNullOrWhiteSpace(userId))
            {
                ModelState.AddModelError(string.Empty, "Debe indicar el ID o el usuario.");
                return View(model);
            }
            // Si parece no ser un GUID, intentamos resolver por nombre de usuario
            if (!Guid.TryParse(userId, out _))
            {
                var resolved = await _identity.GetUserIdByUserNameAsync(userId);
                if (string.IsNullOrWhiteSpace(resolved))
                {
                    ModelState.AddModelError(string.Empty, "Usuario inválido");
                    return View(model);
                }
                userId = resolved;
            }

            var (ok, error) = await _apiAccount.ResetPasswordAsync(userId, model.Token?.Trim() ?? string.Empty, model.Password, model.ConfirmPassword);
            if (!ok)
            {
                ModelState.AddModelError(string.Empty, error);
                return View(model);
            }
            TempData["Message"] = "Contraseña actualizada. Ya puede iniciar sesión.";
            return RedirectToAction(nameof(Login));
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> Confirm(string userId, string token)
        {
            if (string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(token))
            {
                TempData["Error"] = "Enlace de activación inválido.";
                return RedirectToAction(nameof(Login));
            }

            var (ok, error) = await _apiAccount.ConfirmAccountAsync(userId, token);
            if (!ok)
            {
                TempData["Error"] = string.IsNullOrWhiteSpace(error) ? "No fue posible activar la cuenta." : error;
            }
            else
            {
                TempData["Message"] = "Cuenta activada correctamente. Ya puede iniciar sesión.";
            }
            return RedirectToAction(nameof(Login));
        }

        private IActionResult RedirectToRoleHome(string? returnUrl = null)
        {
            if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl)) return Redirect(returnUrl);
            if (User.IsInRole("Admin")) return RedirectToAction("Index", "AdminDashboard");
            if (User.IsInRole("Teller")) return RedirectToAction("Index", "TellerOperations");
            if (User.IsInRole("Client")) return RedirectToAction("Index", "ClientHome");
            return RedirectToAction("Index", "Home");
        }
    }
}
