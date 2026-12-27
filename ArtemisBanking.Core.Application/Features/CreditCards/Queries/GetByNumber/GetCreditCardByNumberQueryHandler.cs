using AutoMapper;
using ArtemisBanking.Core.Application.Dtos;
using ArtemisBanking.Core.Domain.Interfaces;
using MediatR;

namespace ArtemisBanking.Core.Application.Features.CreditCards.Queries.GetByNumber
{
    public class GetCreditCardByNumberQueryHandler : IRequestHandler<GetCreditCardByNumberQuery, CreditCardResponseDto?>
    {
        private readonly ICreditCardRepository _cards;
        private readonly IMapper _mapper;
        public GetCreditCardByNumberQueryHandler(ICreditCardRepository cards, IMapper mapper) { _cards = cards; _mapper = mapper; }
        public async Task<CreditCardResponseDto?> Handle(GetCreditCardByNumberQuery request, CancellationToken cancellationToken)
        {
            var card = await _cards.GetByNumberAsync(request.Number);
            return card == null ? null : _mapper.Map<CreditCardResponseDto>(card);
        }
    }
}
