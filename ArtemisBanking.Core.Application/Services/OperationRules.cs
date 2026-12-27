using ArtemisBanking.Core.Domain.Common.Enums;
using ArtemisBanking.Core.Domain.Entities;

namespace ArtemisBanking.Core.Application;

// El actor se construye a partir de la sesión, nunca con valores del formulario.
public sealed record Operator(string UserId, bool IsTeller = false)
{
    public void RequireOwner(string owner)
    {
        if (string.IsNullOrWhiteSpace(UserId) || (!IsTeller && owner != UserId))
            throw new InvalidOperationException("El producto no está disponible para esta operación.");
    }

    public void RequireSource(SavingsAccount account)
    {
        RequireOwner(account.UserId);
        OperationRules.Active(account);
    }
}

public static class OperationRules
{
    public static void Amount(decimal amount)
    {
        if (amount <= 0 || amount != decimal.Round(amount, 2) || amount > 9999999999999999.99m)
            throw new InvalidOperationException("Indica un monto positivo con un máximo de dos decimales.");
    }

    public static void Active(SavingsAccount account)
    {
        if (account.Estado != AccountStatus.Activa)
            throw new InvalidOperationException("La cuenta no está activa.");
    }
}
