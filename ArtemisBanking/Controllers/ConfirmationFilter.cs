using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Caching.Memory;

namespace ArtemisBanking.Controllers;

// Una confirmación pertenece al usuario y a la operación que acaba de revisar.
// La memoria es local a una sola instancia de la aplicación académica.
public sealed class ConfirmationFilter(IMemoryCache cache) : IActionFilter
{
    private sealed class Ticket(string action, Dictionary<string, object?> values)
    {
        private int used;

        public bool Consume(string? postedAction, IDictionary<string, object?> posted)
        {
            if (postedAction != action + "Post" || Interlocked.Exchange(ref used, 1) != 0) return false;
            return values.All(field => posted.TryGetValue(field.Key, out var value) && Equals(value, field.Value));
        }
    }

    private static string Key(FilterContext context, string nonce)
    {
        var user = context.HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);
        return $"confirm:{context.RouteData.Values["controller"]}:{user}:{nonce}";
    }

    public void OnActionExecuting(ActionExecutingContext context)
    {
        var action = context.RouteData.Values["action"]?.ToString();
        if (action?.EndsWith("ConfirmPost", StringComparison.Ordinal) != true) return;
        var request = context.HttpContext.Request;
        var nonce = request.HasFormContentType ? request.Form["confirmation"].ToString() : string.Empty;
        var key = Key(context, nonce);
        if (!context.ModelState.IsValid || !cache.TryGetValue<Ticket>(key, out var ticket) ||
            ticket is null || !ticket.Consume(action, context.ActionArguments))
        {
            context.Result = new BadRequestObjectResult("La confirmación no es válida o ya se utilizó. Revisa los movimientos.");
            return;
        }
        cache.Remove(key);
    }

    public void OnActionExecuted(ActionExecutedContext context)
    {
        if (context.Result is not ViewResult result || result.ViewData is not { } data) return;
        var action = result.ViewName ?? context.RouteData.Values["action"]?.ToString();
        if (action?.EndsWith("Confirm", StringComparison.Ordinal) != true) return;
        var nonce = Guid.NewGuid().ToString("N");
        var values = new Dictionary<string, object?>();
        foreach (var name in new[] { "amount", "from", "to", "account", "fromAccount", "cardNumber", "loanNumber" })
        {
            if (!data.TryGetValue(name, out var value)) continue;
            var field = name == "to" && action == "TransferToBeneficiaryConfirm" ? "beneficiary" : name;
            values.Add(field, value);
        }
        cache.Set(Key(context, nonce), new Ticket(action, values), TimeSpan.FromMinutes(10));
        data["Confirmation"] = nonce;
    }
}
