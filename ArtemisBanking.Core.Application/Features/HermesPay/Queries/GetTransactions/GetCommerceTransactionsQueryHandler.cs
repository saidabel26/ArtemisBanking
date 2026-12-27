using ArtemisBanking.Core.Application.Dtos;
using ArtemisBanking.Core.Application.Dtos.Common;
using ArtemisBanking.Core.Application.Interfaces;
using ArtemisBanking.Core.Domain.Common.Enums;
using ArtemisBanking.Core.Domain.Interfaces;
using MediatR;

namespace ArtemisBanking.Core.Application.Features.HermesPay.Queries.GetTransactions
{
    public class GetCommerceTransactionsQueryHandler : IRequestHandler<GetCommerceTransactionsQuery, PagedResultDto<CommerceTransactionDto>>
    {
        private readonly ICommerceRepository _commerces;
        private readonly ISavingsAccountRepository _accounts;
        private readonly ITransactionRepository _transactions;
        private readonly IIdentityService _identity;
        public GetCommerceTransactionsQueryHandler(ICommerceRepository commerces, ISavingsAccountRepository accounts, ITransactionRepository transactions, IIdentityService identity)
        { _commerces = commerces; _accounts = accounts; _transactions = transactions; _identity = identity; }

        public async Task<PagedResultDto<CommerceTransactionDto>> Handle(GetCommerceTransactionsQuery request, CancellationToken cancellationToken)
        {
            // Determine commerce by role
            string effectiveCommerceId = request.UserRoleFromToken?.Equals("Commerce", StringComparison.OrdinalIgnoreCase) == true
                ? (await _commerces.GetByUserIdAsync(request.UserIdFromToken!))?.Id.ToString() ?? throw new InvalidOperationException("Comercio no encontrado para el usuario")
                : request.CommerceId;

            if (!Guid.TryParse(effectiveCommerceId, out var commerceGuid)) throw new InvalidOperationException("Comercio inválido");
            var commerce = await _commerces.GetByIdAsync(commerceGuid) ?? throw new InvalidOperationException("Comercio no encontrado");

            var accounts = await _accounts.GetByUserAsync(commerce.UsuarioComercioId!);
            var acc = accounts.FirstOrDefault(a => a.EsPrincipal) ?? throw new InvalidOperationException("Cuenta principal no encontrada");

            var list = await _transactions.GetByAccountIdAsync(acc.Id);
            var page = request.Page < 1 ? 1 : request.Page; var size = request.Size < 1 ? 20 : request.Size > 200 ? 200 : request.Size;
            var total = list.Count;
            var items = list.Skip((page - 1) * size).Take(size).Select(t => new CommerceTransactionDto(t.Fecha, t.Monto, t.Tipo == TransactionType.Credito ? "CRÉDITO" : "DÉBITO", t.Beneficiario, t.Origen, t.Estado == TransactionState.Aprobada ? "APROBADA" : "RECHAZADA"));
            return new PagedResultDto<CommerceTransactionDto>(page, size, total, items);
        }
    }
}
