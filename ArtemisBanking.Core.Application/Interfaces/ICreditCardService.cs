using ArtemisBanking.Core.Domain.Entities;

namespace ArtemisBanking.Core.Application.Interfaces
{
    public interface ICreditCardService
    {
        Task<CreditCard> IssueCardAsync(string clientId, decimal limite, string adminId, string cvcPlain);
        Task<CreditCardConsumption> RegisterConsumptionAsync(string cardNumber, decimal monto, string comercioNombre);
        Task PayCreditCardAsync(string cardNumber, decimal amount);
    }
}
