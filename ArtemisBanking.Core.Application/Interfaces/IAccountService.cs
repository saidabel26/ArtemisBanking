using ArtemisBanking.Core.Domain.Entities;

namespace ArtemisBanking.Core.Application.Interfaces
{
    public interface IAccountService
    {
        Task<SavingsAccount> CreateAccountAsync(string userId, bool principal, decimal initialBalance = 0);
        Task DepositAsync(string accountNumber, decimal amount);
        Task WithdrawAsync(string accountNumber, decimal amount);
        Task<(SavingsAccount From, SavingsAccount To)> TransferAsync(string fromAccountNumber, string toAccountNumber, decimal amount, Operator actor, bool ownAccounts);
    }
}
