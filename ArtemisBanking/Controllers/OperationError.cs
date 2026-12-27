using Microsoft.EntityFrameworkCore;

namespace ArtemisBanking.Controllers;

internal static class OperationError
{
    public static string Message(Exception error) => error switch
    {
        DbUpdateConcurrencyException => "El saldo cambió. Revisa los movimientos antes de confirmar de nuevo.",
        InvalidOperationException when error.Source == "ArtemisBanking.Core.Application" => error.Message,
        _ => "No se pudo verificar la operación. Revisa los movimientos antes de volver a intentarlo."
    };
}
