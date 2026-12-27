using ArtemisBanking.Core.Application.Interfaces;
using ArtemisBanking.Core.Domain.Common.Enums;
using ArtemisBanking.Core.Domain.Entities;
using ArtemisBanking.Core.Domain.Interfaces;

namespace ArtemisBanking.Core.Application.Services
{
    internal class CreditCardService : ICreditCardService
    {
        private readonly ICreditCardRepository _cards;
        private readonly IUniqueNumberGenerator _numbers;
        private readonly IUnitOfWork _uow;
        public CreditCardService(ICreditCardRepository cards, IUniqueNumberGenerator numbers, IUnitOfWork uow)
        { _cards = cards; _numbers = numbers; _uow = uow; }

        public async Task<CreditCard> IssueCardAsync(string clientId, decimal limite, string adminId, string cvcPlain)
        {
            OperationRules.Amount(limite);
            var numero = await _numbers.GenerateUniqueCreditCardNumberAsync();
            // Si no viene CVC, generarlo (3 dígitos) y guardar su hash
            if (string.IsNullOrWhiteSpace(cvcPlain))
            {
                cvcPlain = System.Security.Cryptography.RandomNumberGenerator.GetInt32(1000).ToString("000");
            }
            var cvcHash = _numbers.GenerateCvcHash(cvcPlain);
            var exp = DateTime.UtcNow.AddYears(3).ToString("MM/yy");
            var card = new CreditCard
            {
                Numero = numero,
                Limite = limite,
                MontoAdeudado = 0,
                FechaExpiracion = exp,
                CvcHash = cvcHash,
                Estado = CreditCardStatus.Activa,
                ClienteId = clientId,
                AdminAsignadorId = adminId
            };
            await _cards.AddAsync(card);
            await _uow.SaveChangesAsync();
            return card;
        }

        public async Task<CreditCardConsumption> RegisterConsumptionAsync(string cardNumber, decimal monto, string comercioNombre)
        {
            var card = await _cards.GetByNumberAsync(cardNumber) ?? throw new InvalidOperationException("Tarjeta no encontrada");
            if (card.MontoAdeudado + monto > card.Limite) throw new InvalidOperationException("Límite excedido");
            var cons = new CreditCardConsumption
            {
                CreditCardId = card.Id,
                Monto = monto,
                ComercioNombreOAvance = comercioNombre,
                Estado = ConsumptionState.Aprobado
            };
            card.MontoAdeudado += monto;
            card.Consumos.Add(cons);
            await _cards.UpdateAsync(card);
            await _uow.SaveChangesAsync();
            return cons;
        }

        public async Task PayCreditCardAsync(string cardNumber, decimal amount)
        {
            var card = await _cards.GetByNumberAsync(cardNumber) ?? throw new InvalidOperationException("Tarjeta no encontrada");
            if (amount <= 0) throw new InvalidOperationException("Monto inválido");
            card.MontoAdeudado -= amount;
            if (card.MontoAdeudado < 0) card.MontoAdeudado = 0;
            await _cards.UpdateAsync(card);
            await _uow.SaveChangesAsync();
        }
    }
}
