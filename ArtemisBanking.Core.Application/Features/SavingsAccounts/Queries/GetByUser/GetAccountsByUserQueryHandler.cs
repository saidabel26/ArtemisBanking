using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using AutoMapper;
using ArtemisBanking.Core.Application.Dtos;
using ArtemisBanking.Core.Domain.Interfaces;
using MediatR;

namespace ArtemisBanking.Core.Application.Features.SavingsAccounts.Queries.GetByUser
{
    public class GetAccountsByUserQueryHandler : IRequestHandler<GetAccountsByUserQuery, IEnumerable<SavingsAccountDto>>
    {
        private readonly ISavingsAccountRepository _accounts;
        private readonly IMapper _mapper;
        public GetAccountsByUserQueryHandler(ISavingsAccountRepository accounts, IMapper mapper) { _accounts = accounts; _mapper = mapper; }
        public async Task<IEnumerable<SavingsAccountDto>> Handle(GetAccountsByUserQuery request, CancellationToken cancellationToken)
        {
            var list = await _accounts.GetByUserAsync(request.UserId);
            return list.Select(a => _mapper.Map<SavingsAccountDto>(a));
        }
    }
}
