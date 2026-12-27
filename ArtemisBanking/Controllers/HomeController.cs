using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ArtemisBanking.Controllers
{
    public class HomeController : Controller
    {
        [AllowAnonymous]
        [HttpGet]
        public IActionResult Index()
        {
            if (User?.Identity?.IsAuthenticated == true)
            {
                if (User.IsInRole("Admin")) return RedirectToAction("Index", "AdminDashboard");
                if (User.IsInRole("Teller")) return RedirectToAction("Index", "TellerOperations");
                if (User.IsInRole("Client")) return RedirectToAction("Index", "ClientHome");
            }
            return RedirectToAction("Login", "Account");
        }

        [AllowAnonymous]
        [HttpGet]
        public IActionResult AccessDenied()
        {
            return View();
        }
        [AllowAnonymous]
        [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
        public IActionResult Error() => Problem("No fue posible completar la solicitud. Comprueba los movimientos antes de reintentar.");

    }
}
