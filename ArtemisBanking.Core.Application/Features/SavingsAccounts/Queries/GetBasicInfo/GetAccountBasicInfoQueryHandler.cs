using ArtemisBanking.Core.Application.Dtos.Savings;
using ArtemisBanking.Core.Application.Interfaces;
using ArtemisBanking.Core.Domain.Interfaces;
using MediatR;

namespace ArtemisBanking.Core.Application.Features.SavingsAccounts.Queries.GetBasicInfo
{
    public class GetAccountBasicInfoQueryHandler : IRequestHandler<GetAccountBasicInfoQuery, SavingsAccountBasicInfoDto?>
    {
        private readonly ISavingsAccountRepository _accounts;
        private readonly IIdentityService _identity;
        public GetAccountBasicInfoQueryHandler(ISavingsAccountRepository accounts, IIdentityService identity) { _accounts = accounts; _identity = identity; }

        public async Task<SavingsAccountBasicInfoDto?> Handle(GetAccountBasicInfoQuery request, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(request.AccountNumber)) return null;
            var acc = await _accounts.GetByNumberAsync(request.AccountNumber);
            if (acc == null) return null;
            var owner = await _identity.GetByIdAsync(acc.UserId);
            var first = owner?.FirstName ?? string.Empty;
            var last = owner?.LastName ?? string.Empty;
            return new SavingsAccountBasicInfoDto(acc.NumeroCuenta, acc.UserId, first, last, acc.Estado.ToString());
        }
    }
}
