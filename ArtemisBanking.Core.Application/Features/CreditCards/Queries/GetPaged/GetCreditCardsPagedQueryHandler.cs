using ArtemisBanking.Core.Application.Dtos;
using ArtemisBanking.Core.Application.Dtos.Common;
using ArtemisBanking.Core.Application.Interfaces;
using ArtemisBanking.Core.Domain.Common.Enums;
using ArtemisBanking.Core.Domain.Interfaces;
using MediatR;

namespace ArtemisBanking.Core.Application.Features.CreditCards.Queries.GetPaged
{
    public class GetCreditCardsPagedQueryHandler : IRequestHandler<GetCreditCardsPagedQuery, PagedResultDto<CreditCardListItemDto>>
    {
        private readonly ICreditCardRepository _repo;
        private readonly IIdentityService _identity;
        public GetCreditCardsPagedQueryHandler(ICreditCardRepository repo, IIdentityService identity)
        { _repo = repo; _identity = identity; }

        public async Task<PagedResultDto<CreditCardListItemDto>> Handle(GetCreditCardsPagedQuery request, CancellationToken cancellationToken)
        {
            var page = request.Page < 1 ? 1 : request.Page;
            var size = request.Size < 1 ? 20 : request.Size > 200 ? 200 : request.Size;
            CreditCardStatus? status = null;
            if (Enum.TryParse<CreditCardStatus>(request.Estado ?? string.Empty, true, out var st)) status = st;
            string? clientId = null;
            if (!string.IsNullOrWhiteSpace(request.Cedula))
            {
                clientId = await _identity.GetUserIdByCedulaAsync(request.Cedula);
                if (clientId == null) return new PagedResultDto<CreditCardListItemDto>(page, size, 0, Array.Empty<CreditCardListItemDto>());
            }

            var (items, total) = await _repo.GetPagedAsync(page, size, status, clientId);
            var mapped = items.Select(c => new CreditCardListItemDto
            {
                Numero = c.Numero,
                Cliente = c.ClienteId,
                Limite = c.Limite,
                FechaExpiracion = c.FechaExpiracion,
                MontoAdeudado = c.MontoAdeudado,
                Estado = c.Estado.ToString()
            });
            return new PagedResultDto<CreditCardListItemDto>(page, size, total, mapped);
        }
    }
}
