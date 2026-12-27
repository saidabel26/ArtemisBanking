using ArtemisBanking.Core.Domain.Common.Enums;
using ArtemisBanking.Core.Domain.Interfaces;
using MediatR;

namespace ArtemisBanking.Core.Application.Features.SavingsAccounts.Commands.CancelSecondary
{
    public class CancelSecondaryAccountCommandHandler : IRequestHandler<CancelSecondaryAccountCommand>
    {
        private readonly ISavingsAccountRepository _accounts;
        private readonly ITransactionRepository _transactions;
        private readonly IUnitOfWork _uow;
        private readonly OperationNotice _notice;
        public CancelSecondaryAccountCommandHandler(ISavingsAccountRepository accounts, ITransactionRepository transactions, IUnitOfWork uow, OperationNotice notice)
        { _accounts = accounts; _transactions = transactions; _uow = uow; _notice = notice;  }
        public async Task Handle(CancelSecondaryAccountCommand request, CancellationToken cancellationToken)
        {
            var acc = await _accounts.GetByNumberAsync(request.Number) ?? throw new KeyNotFoundException("Cuenta no encontrada");
            if (acc.EsPrincipal) throw new InvalidOperationException("No se puede cancelar la cuenta principal");

            decimal balanceTransferido = 0;
            string? principalNumero = null;
            // Transferir saldo a cuenta principal activa del mismo usuario si aplica
            if (acc.Balance > 0)
            {
                var all = await _accounts.GetByUserAsync(acc.UserId);
                var principal = all.FirstOrDefault(a => a.EsPrincipal && a.Estado == AccountStatus.Activa);
                if (principal is null) throw new InvalidOperationException("No hay cuenta principal activa para devolver el saldo.");
                    principalNumero = principal.NumeroCuenta;
                    balanceTransferido = acc.Balance;
                    principal.Balance += acc.Balance;
                    await _accounts.UpdateAsync(principal);

                    await _transactions.AddAsync(new ArtemisBanking.Core.Domain.Entities.Transaction
                    {
                        SavingsAccountId = acc.Id,
                        Monto = acc.Balance,
                        Tipo = TransactionType.Debito,
                        Beneficiario = principal.NumeroCuenta,
                        Origen = acc.NumeroCuenta,
                        Estado = TransactionState.Aprobada
                    });
                    await _transactions.AddAsync(new ArtemisBanking.Core.Domain.Entities.Transaction
                    {
                        SavingsAccountId = principal.Id,
                        Monto = acc.Balance,
                        Tipo = TransactionType.Credito,
                        Beneficiario = principal.NumeroCuenta,
                        Origen = acc.NumeroCuenta,
                        Estado = TransactionState.Aprobada
                    });
                    acc.Balance = 0;
            }

            acc.Estado = AccountStatus.Cancelada;
            await _accounts.UpdateAsync(acc);
            await _uow.SaveChangesAsync();

            // Email al cliente
            
            var last4 = acc.NumeroCuenta[^4..];
            var msg = balanceTransferido > 0 && principalNumero != null
                ? $"La cuenta {acc.NumeroCuenta} ha sido cancelada y se transfirió RD${balanceTransferido:F2} a su cuenta principal {principalNumero}."
                : $"La cuenta {acc.NumeroCuenta} ha sido cancelada sin balance disponible.";
            await _notice.SendAsync(acc.UserId, $"Cuenta cancelada [{last4}]", msg);
        }
    }
}
