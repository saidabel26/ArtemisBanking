using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ArtemisBanking.Controllers
{
    [Authorize(Roles = "Client")]
    public class ClientController : Controller
    {
        [HttpGet]
        public IActionResult Index() => RedirectToAction("Index", "ClientHome");
    }
}
