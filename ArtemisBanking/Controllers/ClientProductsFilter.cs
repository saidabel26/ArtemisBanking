using System.Security.Claims;
using ArtemisBanking.Core.Application.Features.Beneficiaries.Queries.GetAll;
using ArtemisBanking.Core.Application.Features.Client;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ArtemisBanking.Controllers;

public class ClientProductsFilter(IMediator mediator) : IAsyncResultFilter
{
    public async Task OnResultExecutionAsync(ResultExecutingContext context, ResultExecutionDelegate next)
    {
        if (context.Result is ViewResult result && result.ViewData is { } data)
        {
            var userId = context.HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier) ?? throw new UnauthorizedAccessException();
            var products = await mediator.Send(new GetProducts(userId));
            data["Accounts"] = products.Accounts.Select(x => new SelectListItem($"{x.Number} · RD$ {x.Balance:N2}", x.Number)).ToList();
            data["Cards"] = products.Cards.Select(x => new SelectListItem($"•••• {x.Number[^4..]}", x.Number)).ToList();
            data["Loans"] = products.Loans.Select(x => new SelectListItem(x.Number, x.Number)).ToList();
            if (context.RouteData.Values["action"]?.ToString() == "TransferToBeneficiary")
                data["Recipients"] = (await mediator.Send(new GetBeneficiariesQuery(userId))).Select(x =>
                    new SelectListItem($"{x.NombreBeneficiarioCache} {x.ApellidoBeneficiarioCache} · {x.AccountNumberDestino}", x.AccountNumberDestino)).ToList();
        }
        await next();
    }
}
