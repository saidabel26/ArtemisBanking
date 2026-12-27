using ArtemisBanking.Core.Domain.Common.Enums;
using ArtemisBanking.Core.Domain.Interfaces;
using MediatR;

namespace ArtemisBanking.Core.Application.Features.CreditCards.Commands.UpdateLimit
{
    public class UpdateCreditCardLimitCommandHandler : IRequestHandler<UpdateCreditCardLimitCommand>
    {
        private readonly ICreditCardRepository _cards;
        private readonly OperationNotice _notice;
        private readonly IUnitOfWork _uow;
        public UpdateCreditCardLimitCommandHandler(IUnitOfWork uow, ICreditCardRepository cards, OperationNotice notice) { _uow = uow; _cards = cards; _notice = notice;  }
        public async Task Handle(UpdateCreditCardLimitCommand request, CancellationToken cancellationToken)
        {
            var card = await _cards.GetByNumberAsync(request.Number) ?? throw new KeyNotFoundException("Tarjeta no encontrada");
            if (request.NewLimit < card.MontoAdeudado) throw new InvalidOperationException("El nuevo límite no puede ser menor que la deuda");
            OperationRules.Amount(request.NewLimit);
            if (card.Estado != CreditCardStatus.Activa) throw new InvalidOperationException("Tarjeta inactiva");
            card.Limite = request.NewLimit;
            await _cards.UpdateAsync(card);
            await _uow.SaveChangesAsync();

            // Email notificación
            
            var last4 = card.Numero[^4..];
            await _notice.SendAsync(card.ClienteId, $"Límite de tarjeta actualizado [{last4}]", $"El nuevo límite de su tarjeta terminada en {last4} es RD${card.Limite:F2}.");
        }
    }
}
