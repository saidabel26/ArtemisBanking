using ArtemisBanking.Core.Application.Interfaces;
using ArtemisBanking.Core.Domain.Common.Enums;
using ArtemisBanking.Core.Domain.Entities;
using ArtemisBanking.Core.Domain.Interfaces;

namespace ArtemisBanking.Core.Application.Services
{
    internal class AccountService : IAccountService
    {
        private readonly ISavingsAccountRepository _accounts;
        private readonly IUnitOfWork _uow;
        private readonly IUniqueNumberGenerator _numberGen;
        private readonly ITransactionRepository _transactions;

        public AccountService(ISavingsAccountRepository accounts, IUnitOfWork uow, IUniqueNumberGenerator numberGen, ITransactionRepository transactions)
        { _accounts = accounts; _uow = uow; _numberGen = numberGen; _transactions = transactions; }

        public async Task<SavingsAccount> CreateAccountAsync(string userId, bool principal, decimal initialBalance = 0)
        {
            if (initialBalance != 0) OperationRules.Amount(initialBalance);
            var numero = await _numberGen.GenerateUniqueAccountOrLoanNumberAsync();
            var account = new SavingsAccount
            {
                NumeroCuenta = numero,
                Balance = initialBalance,
                TipoCuenta = principal ? AccountType.Principal : AccountType.Secundaria,
                Estado = AccountStatus.Activa,
                UserId = userId
            };
            await _accounts.AddAsync(account);
            if (initialBalance > 0)
            {
                await _transactions.AddAsync(new Transaction
                {
                    SavingsAccountId = account.Id,
                    Monto = initialBalance,
                    Tipo = TransactionType.Credito,
                    Beneficiario = numero,
                    Origen = "DEPOSITO",
                    Estado = TransactionState.Aprobada
                });
            }
            await _uow.SaveChangesAsync();
            return account;
        }

        public async Task DepositAsync(string accountNumber, decimal amount)
        {
            OperationRules.Amount(amount);
            var acc = await _accounts.GetByNumberAsync(accountNumber) ?? throw new InvalidOperationException("Cuenta no encontrada");
            OperationRules.Active(acc);
            acc.Balance += amount;
            await _accounts.UpdateAsync(acc);
            await _transactions.AddAsync(new Transaction
            {
                SavingsAccountId = acc.Id,
                Monto = amount,
                Tipo = TransactionType.Credito,
                Beneficiario = accountNumber,
                Origen = "DEPOSITO",
                Estado = TransactionState.Aprobada
            });
            await _uow.SaveChangesAsync();
        }

        public async Task WithdrawAsync(string accountNumber, decimal amount)
        {
            OperationRules.Amount(amount);
            var acc = await _accounts.GetByNumberAsync(accountNumber) ?? throw new InvalidOperationException("Cuenta no encontrada");
            OperationRules.Active(acc);
            if (acc.Balance < amount) throw new InvalidOperationException("Fondos insuficientes");
            acc.Balance -= amount;
            await _accounts.UpdateAsync(acc);
            await _transactions.AddAsync(new Transaction
            {
                SavingsAccountId = acc.Id,
                Monto = amount,
                Tipo = TransactionType.Debito,
                Beneficiario = accountNumber,
                Origen = "RETIRO",
                Estado = TransactionState.Aprobada
            });
            await _uow.SaveChangesAsync();
        }

        public async Task<(SavingsAccount From, SavingsAccount To)> TransferAsync(string fromAccountNumber, string toAccountNumber, decimal amount, Operator actor, bool ownAccounts)
        {
            OperationRules.Amount(amount);
            if (fromAccountNumber == toAccountNumber) throw new InvalidOperationException("Cuentas iguales");
            var origen = await _accounts.GetByNumberAsync(fromAccountNumber) ?? throw new InvalidOperationException("Cuenta origen no encontrada");
            var destino = await _accounts.GetByNumberAsync(toAccountNumber) ?? throw new InvalidOperationException("Cuenta destino no encontrada");
            actor.RequireSource(origen);
            OperationRules.Active(destino);
            if (ownAccounts) actor.RequireOwner(destino.UserId);
            if (origen.Id == destino.Id) throw new InvalidOperationException("Cuentas iguales");
            if (origen.Balance < amount) throw new InvalidOperationException("Fondos insuficientes");
            origen.Balance -= amount; destino.Balance += amount;
            await _accounts.UpdateAsync(origen); await _accounts.UpdateAsync(destino);
            await _transactions.AddAsync(new Transaction
            {
                SavingsAccountId = origen.Id,
                Monto = amount,
                Tipo = TransactionType.Debito,
                Beneficiario = toAccountNumber,
                Origen = fromAccountNumber,
                Estado = TransactionState.Aprobada
            });
            await _transactions.AddAsync(new Transaction
            {
                SavingsAccountId = destino.Id,
                Monto = amount,
                Tipo = TransactionType.Credito,
                Beneficiario = toAccountNumber,
                Origen = fromAccountNumber,
                Estado = TransactionState.Aprobada
            });
            await _uow.SaveChangesAsync();
            return (origen, destino);
        }
    }
}
