using ArtemisBanking.Core.Domain.Common.Enums;
using ArtemisBanking.Core.Domain.Interfaces;
using MediatR;

namespace ArtemisBanking.Core.Application.Features.CreditCards.Commands.Cancel
{
    public class CancelCreditCardCommandHandler : IRequestHandler<CancelCreditCardCommand>
    {
        private readonly ICreditCardRepository _cards;
        private readonly IUnitOfWork _uow;
        private readonly OperationNotice _notice;
        public CancelCreditCardCommandHandler(ICreditCardRepository cards, IUnitOfWork uow, OperationNotice notice)
        { _cards = cards; _uow = uow; _notice = notice;  }
        public async Task Handle(CancelCreditCardCommand request, CancellationToken cancellationToken)
        {
            var card = await _cards.GetByNumberAsync(request.Number) ?? throw new KeyNotFoundException("Tarjeta no encontrada");
            if (card.MontoAdeudado > 0) throw new InvalidOperationException("No se puede cancelar con deuda pendiente");
            if (card.Estado == CreditCardStatus.Cancelada) return; // idempotencia
            card.Estado = CreditCardStatus.Cancelada;
            await _cards.UpdateAsync(card);
            await _uow.SaveChangesAsync();

            // Email al cliente informando cancelación
            
            var last4 = card.Numero[^4..];
            await _notice.SendAsync(card.ClienteId, $"Tarjeta cancelada [{last4}]", $"Su tarjeta terminada en {last4} fue cancelada el {DateTime.UtcNow:yyyy-MM-dd HH:mm:ss}.");
        }
    }
}
