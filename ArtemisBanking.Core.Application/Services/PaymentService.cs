using ArtemisBanking.Core.Application.Interfaces;
using ArtemisBanking.Core.Domain.Entities;
using ArtemisBanking.Core.Domain.Interfaces;

namespace ArtemisBanking.Core.Application.Services
{
    internal class PaymentService : IPaymentService
    {
        private readonly ICreditCardRepository _cards;
        private readonly IPaymentLogRepository _logs;
        private readonly IUnitOfWork _uow;
        public PaymentService(ICreditCardRepository cards, IPaymentLogRepository logs, IUnitOfWork uow) { _cards = cards; _logs = logs; _uow = uow; }
        public async Task<PaymentLog> ProcessCommercePaymentAsync(string cardNumber, decimal monto, string commerceName, int commerceId)
        {
            var card = await _cards.GetByNumberAsync(cardNumber) ?? throw new InvalidOperationException("Tarjeta no encontrada");
            if (card.MontoAdeudado + monto > card.Limite) throw new InvalidOperationException("Límite excedido");
            card.MontoAdeudado += monto;
            var log = new PaymentLog
            {
                CreditCardId = card.Id,
                CommerceName = commerceName,
                Monto = monto,
                Ultimos4Tarjeta = card.Numero[^4..],
                Estado = "APROBADO",
                CommerceId = commerceId
            };
            await _cards.UpdateAsync(card);
            await _logs.AddAsync(log);
            await _uow.SaveChangesAsync();
            return log;
        }
    }
}
