using System.Globalization;
using ArtemisBanking.Core.Application.Dtos;
using ArtemisBanking.Core.Application.Interfaces;
using ArtemisBanking.Core.Domain.Common.Enums;
using ArtemisBanking.Core.Domain.Entities;
using ArtemisBanking.Core.Domain.Interfaces;
using MediatR;

namespace ArtemisBanking.Core.Application.Features.HermesPay.Commands.ProcessPayment
{
    public class ProcessPaymentCommandHandler : IRequestHandler<ProcessPaymentCommand>
    {
        private readonly ICreditCardRepository _cards;
        private readonly ISavingsAccountRepository _accounts;
        private readonly ICommerceRepository _commerces;
        private readonly ITransactionRepository _transactions;
        private readonly IUnitOfWork _uow;
        private readonly IUniqueNumberGenerator _crypto;
        private readonly OperationNotice _notice;

        public ProcessPaymentCommandHandler(
            ICreditCardRepository cards,
            ISavingsAccountRepository accounts,
            ICommerceRepository commerces,
            ITransactionRepository transactions,
            IUnitOfWork uow,
            IUniqueNumberGenerator crypto,
            OperationNotice notice)
        {
            _cards = cards; _accounts = accounts; _commerces = commerces; _transactions = transactions; _uow = uow; _crypto = crypto; _notice = notice;
        }

        public async Task Handle(ProcessPaymentCommand request, CancellationToken cancellationToken)
        {
            // Determine effective commerce id
            string effectiveCommerceId = request.UserRoleFromToken?.Equals("Commerce", StringComparison.OrdinalIgnoreCase) == true
                ? (await _commerces.GetByUserIdAsync(request.UserIdFromToken!))?.Id.ToString() ?? throw new InvalidOperationException("Token inválido para comercio")
                : request.CommerceId;

            if (!Guid.TryParse(effectiveCommerceId, out var commerceGuid)) throw new InvalidOperationException("Comercio inválido");
            var commerce = await _commerces.GetByIdAsync(commerceGuid) ?? throw new InvalidOperationException("Comercio no encontrado");
            if (!commerce.Activo) throw new InvalidOperationException("Comercio inactivo");

            var dto = request.Request;
            if (string.IsNullOrWhiteSpace(dto.CardNumber) || string.IsNullOrWhiteSpace(dto.MonthExpirationCard) || string.IsNullOrWhiteSpace(dto.YearExpirationCard) || string.IsNullOrWhiteSpace(dto.CVC))
                throw new InvalidOperationException("Datos incompletos");
            OperationRules.Amount(dto.TransactionAmount);
            if (dto.CardNumber.Length != 16 || !dto.CardNumber.All(char.IsAsciiDigit) ||
                dto.CVC.Length != 3 || !dto.CVC.All(char.IsAsciiDigit) ||
                dto.MonthExpirationCard.Length != 2 || dto.YearExpirationCard.Length is not (2 or 4))
                throw new InvalidOperationException("Formato de tarjeta inválido.");
            var card = await _cards.GetByNumberAsync(dto.CardNumber) ?? throw new InvalidOperationException("Tarjeta no encontrada");
            if (card.Estado != CreditCardStatus.Activa) throw new InvalidOperationException("Tarjeta inactiva");

            // Validate expiration
            var expString = card.FechaExpiracion; // MM/yy
            if (!DateTime.TryParseExact($"01/{expString}", "dd/MM/yy", CultureInfo.InvariantCulture, DateTimeStyles.None, out var cardExp))
                throw new InvalidOperationException("Expiración inválida en tarjeta");
            if (!int.TryParse(dto.MonthExpirationCard, out var m) || !int.TryParse(dto.YearExpirationCard, out var y))
                throw new InvalidOperationException("Expiración inválida");
            // Normalize two-digit year
            if (y >= 2000 && y <= 2099) y %= 100;
            else if (y > 99) throw new InvalidOperationException("Año inválido");
            if (!DateTime.TryParseExact($"01/{m:00}/{y:00}", "dd/MM/yy", CultureInfo.InvariantCulture, DateTimeStyles.None, out var reqExp))
                throw new InvalidOperationException("Expiración inválida");
            if (reqExp != cardExp) throw new InvalidOperationException("Fecha de expiración incorrecta");
            if (cardExp.AddMonths(1) <= DateTime.UtcNow)
                throw new InvalidOperationException("Tarjeta expirada");

            // Validate CVC
            var cvcHash = _crypto.GenerateCvcHash(dto.CVC);
            if (!string.Equals(cvcHash, card.CvcHash, StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("CVC inválido");

            var amount = dto.TransactionAmount;
            if (amount <= 0) throw new InvalidOperationException("Monto inválido");
            if (card.MontoAdeudado + amount > card.Limite) throw new InvalidOperationException("Límite disponible insuficiente");

            // Credit to commerce principal account
            if (string.IsNullOrWhiteSpace(commerce.UsuarioComercioId)) throw new InvalidOperationException("Comercio sin usuario asociado");
            var accounts = await _accounts.GetByUserAsync(commerce.UsuarioComercioId);
            var acc = accounts.FirstOrDefault(a => a.EsPrincipal && a.Estado == AccountStatus.Activa) ?? throw new InvalidOperationException("Cuenta principal de comercio no encontrada");
            acc.Balance += amount;
            await _accounts.UpdateAsync(acc);

            // Register card consumption
            card.MontoAdeudado += amount;
            card.Consumos.Add(new CreditCardConsumption
            {
                CreditCardId = card.Id,
                Monto = amount,
                ComercioNombreOAvance = commerce.Name,
                Estado = ConsumptionState.Aprobado
            });
            await _cards.UpdateAsync(card);

            // Register transaction in commerce account
            await _transactions.AddAsync(new Transaction
            {
                SavingsAccountId = acc.Id,
                Monto = amount,
                Tipo = TransactionType.Credito,
                Beneficiario = acc.NumeroCuenta,
                Origen = $"TARJETA {card.Numero[^4..]}",
                Estado = TransactionState.Aprobada
            });

            await _uow.SaveChangesAsync();

            var last4 = card.Numero[^4..];
            var description = $"RD$ {amount:F2} en {System.Net.WebUtility.HtmlEncode(commerce.Name)}, tarjeta {last4}, {DateTime.UtcNow:yyyy-MM-dd HH:mm:ss} UTC.";
            await _notice.SendAsync(card.ClienteId, $"Consumo realizado con la tarjeta [{last4}]", description);
            await _notice.SendAsync(commerce.UsuarioComercioId, $"Pago recibido a través de tarjeta [{last4}]", description);
        }
    }
}
