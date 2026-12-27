using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ArtemisBanking.Controllers
{
    [Authorize(Roles = "Teller")]
    public class TellerController : Controller
    {
        [HttpGet]
        public IActionResult Index() => RedirectToAction("Index", "TellerOperations");
    }
}
