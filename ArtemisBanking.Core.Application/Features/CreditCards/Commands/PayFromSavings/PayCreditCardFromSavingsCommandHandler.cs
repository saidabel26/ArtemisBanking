using ArtemisBanking.Core.Domain.Common.Enums;
using ArtemisBanking.Core.Domain.Interfaces;
using MediatR;

namespace ArtemisBanking.Core.Application.Features.CreditCards.Commands.PayFromSavings
{
    public class PayCreditCardFromSavingsCommandHandler : IRequestHandler<PayCreditCardFromSavingsCommand>
    {
        private readonly ISavingsAccountRepository _accounts;
        private readonly ICreditCardRepository _cards;
        private readonly ITransactionRepository _transactions;
        private readonly IUnitOfWork _uow;
        private readonly OperationNotice _notice;
        public PayCreditCardFromSavingsCommandHandler(ISavingsAccountRepository accounts, ICreditCardRepository cards, ITransactionRepository transactions, IUnitOfWork uow, OperationNotice notice)
        { _accounts = accounts; _cards = cards; _transactions = transactions; _uow = uow; _notice = notice;  }
        public async Task Handle(PayCreditCardFromSavingsCommand request, CancellationToken cancellationToken)
        {
            var acc = await _accounts.GetByNumberAsync(request.FromAccountNumber) ?? throw new InvalidOperationException("Cuenta no encontrada");
            var card = await _cards.GetByNumberAsync(request.CardNumber) ?? throw new InvalidOperationException("Tarjeta no encontrada");
            request.Actor.RequireSource(acc);
            request.Actor.RequireOwner(card.ClienteId);
            OperationRules.Amount(request.Amount);
            if (card.Estado != CreditCardStatus.Activa) throw new InvalidOperationException("Tarjeta inactiva");
            if (request.Amount <= 0) throw new InvalidOperationException("Monto inválido");
            if (acc.Balance < request.Amount) throw new InvalidOperationException("Fondos insuficientes");
            // Ajustar monto a la deuda si se excede
            var pago = Math.Min(request.Amount, card.MontoAdeudado);
            if (pago <= 0) throw new InvalidOperationException("La tarjeta no tiene deuda.");
            acc.Balance -= pago;
            card.MontoAdeudado -= pago;
            await _accounts.UpdateAsync(acc);
            await _cards.UpdateAsync(card);
            // Registrar transacciones
            await _transactions.AddAsync(new Core.Domain.Entities.Transaction
            {
                SavingsAccountId = acc.Id,
                Monto = pago,
                Tipo = TransactionType.Debito,
                Beneficiario = $"TARJETA {card.Numero[^4..]}",
                Origen = $"PAGO TARJETA {card.Numero[^4..]}",
                Estado = TransactionState.Aprobada
            });
            await _uow.SaveChangesAsync();

            // Email al cliente
            
            var last4Card = card.Numero[^4..];
            var last4Acc = acc.NumeroCuenta[^4..];
            await _notice.SendAsync(acc.UserId, $"Pago realizado a la tarjeta [{last4Card}]",
                $"Se pagó RD${pago:F2} a la tarjeta terminada en {last4Card} desde la cuenta {last4Acc} el {DateTime.UtcNow:yyyy-MM-dd HH:mm:ss}.");
        }
    }
}
