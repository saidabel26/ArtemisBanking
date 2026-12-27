using ArtemisBanking.Core.Application.Interfaces;
using ArtemisBanking.Core.Domain.Common.Enums;
using ArtemisBanking.Core.Domain.Entities;
using ArtemisBanking.Core.Domain.Interfaces;
using MediatR;

namespace ArtemisBanking.Core.Application.Features.Loans.Commands.Pay
{
    public class PayLoanFromSavingsCommandHandler : IRequestHandler<PayLoanFromSavingsCommand>
    {
        private readonly ISavingsAccountRepository _accounts;
        private readonly ILoanService _loans;
        private readonly IUnitOfWork _uow;
        private readonly OperationNotice _notice;
        private readonly ITransactionRepository _transactions;
        public PayLoanFromSavingsCommandHandler(ISavingsAccountRepository accounts, ILoanService loans, IUnitOfWork uow, OperationNotice notice, ITransactionRepository transactions)
        { _accounts = accounts; _loans = loans; _uow = uow;  _notice = notice; _transactions = transactions; }
        public async Task Handle(PayLoanFromSavingsCommand request, CancellationToken cancellationToken)
        {
            var acc = await _accounts.GetByNumberAsync(request.FromAccountNumber) ?? throw new InvalidOperationException("Cuenta no encontrada");
            request.Actor.RequireSource(acc);
            OperationRules.Amount(request.Amount);
            if (acc.Balance < request.Amount) throw new InvalidOperationException("Fondos insuficientes");
            acc.Balance -= request.Amount;
            await _accounts.UpdateAsync(acc);
            var leftover = await _loans.PayInstallmentAsync(request.LoanNumber, 0, request.Amount, request.Actor);
            var applied = request.Amount - leftover;
            // Registrar débito por el total antes de devolver el excedente
            await _transactions.AddAsync(new Transaction
            {
                SavingsAccountId = acc.Id,
                Monto = request.Amount,
                Tipo = TransactionType.Debito,
                Beneficiario = request.LoanNumber,
                Origen = acc.NumeroCuenta,
                Estado = TransactionState.Aprobada
            });
            // Reembolsar sobrante a la cuenta origen si existe
            if (leftover > 0)
            {
                acc.Balance += leftover;
                await _accounts.UpdateAsync(acc);
                await _transactions.AddAsync(new Transaction
                {
                    SavingsAccountId = acc.Id,
                    Monto = leftover,
                    Tipo = TransactionType.Credito,
                    Beneficiario = acc.NumeroCuenta,
                    Origen = $"REEMBOLSO PAGO PRÉSTAMO {request.LoanNumber}",
                    Estado = TransactionState.Aprobada
                });
            }
            await _uow.SaveChangesAsync();

            // Email al cliente
            
            var last4Acc = acc.NumeroCuenta[^4..];
            await _notice.SendAsync(acc.UserId, $"Pago realizado al préstamo [{request.LoanNumber}]",
                $"Se pagó RD${applied:F2} al préstamo {request.LoanNumber} desde la cuenta {last4Acc} el {DateTime.UtcNow:yyyy-MM-dd HH:mm:ss}." + (leftover > 0 ? $" Se reembolsó RD${leftover:F2} por sobrante." : string.Empty));
        }
    }
}
