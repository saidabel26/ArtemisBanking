using ArtemisBanking.Core.Application.Dtos;
using ArtemisBanking.Core.Application.Interfaces;
using AutoMapper;
using MediatR;

namespace ArtemisBanking.Core.Application.Features.CreditCards.Commands.Issue
{
    public class IssueCreditCardCommandHandler : IRequestHandler<IssueCreditCardCommand, CreditCardResponseDto>
    {
        private readonly ICreditCardService _cards;
        private readonly IMapper _mapper;
        private readonly IIdentityService _identity;
        public IssueCreditCardCommandHandler(IIdentityService identity, ICreditCardService cards, IMapper mapper) { _identity = identity; _cards = cards; _mapper = mapper; }
        public async Task<CreditCardResponseDto> Handle(IssueCreditCardCommand request, CancellationToken cancellationToken)
        {
            var client = await _identity.GetByIdAsync(request.ClientId);
            if (client is null || !client.Active || !client.Roles.Contains("Client"))
                throw new InvalidOperationException("Selecciona un cliente activo.");
            var card = await _cards.IssueCardAsync(request.ClientId, request.Limit, request.AdminId, request.CvcPlain);
            return _mapper.Map<CreditCardResponseDto>(card);
        }
    }
}
