using System.Security.Claims;
using ArtemisBanking.Core.Application.Features.Client;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ArtemisBanking.Controllers;

[Authorize(Roles = "Client")]
public class ClientHomeController(IMediator mediator) : Controller
{
    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier) ?? throw new UnauthorizedAccessException();

    [HttpGet]
    public async Task<IActionResult> Index() => View(await mediator.Send(new GetProducts(UserId)));

    [HttpGet]
    public async Task<IActionResult> Details(string type, string number)
    {
        var detail = await mediator.Send(new GetDetails(UserId, type, number));
        return detail is null ? NotFound() : View(detail);
    }
}
