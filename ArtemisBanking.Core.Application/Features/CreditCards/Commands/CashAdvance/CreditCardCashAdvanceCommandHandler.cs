using ArtemisBanking.Core.Domain.Common.Enums;
using ArtemisBanking.Core.Domain.Entities;
using ArtemisBanking.Core.Domain.Interfaces;
using MediatR;

namespace ArtemisBanking.Core.Application.Features.CreditCards.Commands.CashAdvance
{
    public class CreditCardCashAdvanceCommandHandler : IRequestHandler<CreditCardCashAdvanceCommand>
    {
        private readonly ICreditCardRepository _cards;
        private readonly ISavingsAccountRepository _accounts;
        private readonly ITransactionRepository _transactions;
        private readonly IUnitOfWork _uow;
        private readonly Core.Application.Interfaces.IUniqueNumberGenerator _crypto;
        private readonly OperationNotice _notice;
        public CreditCardCashAdvanceCommandHandler(
            ICreditCardRepository cards,
            ISavingsAccountRepository accounts,
            ITransactionRepository transactions,
            IUnitOfWork uow,
            Core.Application.Interfaces.IUniqueNumberGenerator crypto,
            OperationNotice notice)
        { _cards = cards; _accounts = accounts; _transactions = transactions; _uow = uow; _crypto = crypto; _notice = notice;  }

        public async Task Handle(CreditCardCashAdvanceCommand request, CancellationToken cancellationToken)
        {
            var card = await _cards.GetByNumberAsync(request.CardNumber) ?? throw new InvalidOperationException("Tarjeta no encontrada");
            var acc = await _accounts.GetByNumberAsync(request.ToAccountNumber) ?? throw new InvalidOperationException("Cuenta destino no encontrada");
            request.Actor.RequireOwner(card.ClienteId);
            request.Actor.RequireSource(acc);
            OperationRules.Amount(request.Amount);
            if (card.Estado != CreditCardStatus.Activa) throw new InvalidOperationException("Tarjeta inactiva");
            if (request.Amount <= 0) throw new InvalidOperationException("Monto inválido");
            // Límite disponible y tasa de avance 6.25%
            var fee = Math.Round(request.Amount * 0.0625m, 2);
            var total = request.Amount + fee;
            if (card.MontoAdeudado + total > card.Limite) throw new InvalidOperationException("Límite disponible insuficiente");
            // Validar CVC
            var cvcHash = _crypto.GenerateCvcHash(request.CvcPlain);
            if (!string.Equals(cvcHash, card.CvcHash, StringComparison.OrdinalIgnoreCase)) throw new InvalidOperationException("CVC inválido");

            // Aumentar deuda por total (monto + fee)
            card.MontoAdeudado += total;
            card.Consumos.Add(new CreditCardConsumption
            {
                CreditCardId = card.Id,
                Monto = total,
                ComercioNombreOAvance = "AVANCE",
                Estado = ConsumptionState.Aprobado
            });
            await _cards.UpdateAsync(card);

            // Acreditar a cuenta destino
            acc.Balance += request.Amount;
            await _accounts.UpdateAsync(acc);
            await _transactions.AddAsync(new Transaction
            {
                SavingsAccountId = acc.Id,
                Monto = request.Amount,
                Tipo = TransactionType.Credito,
                Beneficiario = acc.NumeroCuenta,
                Origen = $"AVANCE TARJETA {card.Numero[^4..]}",
                Estado = TransactionState.Aprobada
            });

            await _uow.SaveChangesAsync();

            // Email al cliente
            
            var last4Card = card.Numero[^4..];
            var last4Acc = acc.NumeroCuenta[^4..];
            await _notice.SendAsync(card.ClienteId, $"Avance de efectivo desde la tarjeta [{last4Card}]",
                $"Se realizó un avance de RD${request.Amount:F2} a su cuenta {last4Acc} el {DateTime.UtcNow:yyyy-MM-dd HH:mm:ss}.");
        }
    }
}
