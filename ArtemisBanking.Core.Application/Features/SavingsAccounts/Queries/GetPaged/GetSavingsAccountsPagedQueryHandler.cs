using ArtemisBanking.Core.Application.Dtos;
using ArtemisBanking.Core.Application.Dtos.Common;
using ArtemisBanking.Core.Application.Interfaces;
using ArtemisBanking.Core.Domain.Common.Enums;
using ArtemisBanking.Core.Domain.Interfaces;
using AutoMapper;
using MediatR;

namespace ArtemisBanking.Core.Application.Features.SavingsAccounts.Queries.GetPaged
{
    public class GetSavingsAccountsPagedQueryHandler : IRequestHandler<GetSavingsAccountsPagedQuery, PagedResultDto<SavingsAccountDto>>
    {
        private readonly ISavingsAccountRepository _repo;
        private readonly IIdentityService _identity;
        private readonly IMapper _mapper;
        public GetSavingsAccountsPagedQueryHandler(ISavingsAccountRepository repo, IIdentityService identity, IMapper mapper)
        { _repo = repo; _identity = identity; _mapper = mapper; }

        public async Task<PagedResultDto<SavingsAccountDto>> Handle(GetSavingsAccountsPagedQuery request, CancellationToken cancellationToken)
        {
            var page = request.Page < 1 ? 1 : request.Page;
            var size = request.Size < 1 ? 20 : request.Size > 200 ? 200 : request.Size;

            AccountStatus? status = null;
            if (Enum.TryParse<AccountStatus>(request.Estado ?? string.Empty, true, out var st)) status = st;
            AccountType? tipo = null;
            if (Enum.TryParse<AccountType>(request.Tipo ?? string.Empty, true, out var tp)) tipo = tp;

            string? userId = null;
            if (!string.IsNullOrWhiteSpace(request.Cedula))
            {
                userId = await _identity.GetUserIdByCedulaAsync(request.Cedula);
                if (userId == null) return new PagedResultDto<SavingsAccountDto>(page, size, 0, Array.Empty<SavingsAccountDto>());
            }

            var (items, total) = await _repo.GetPagedAsync(page, size, status, tipo, userId);
            var mapped = items.Select(_mapper.Map<SavingsAccountDto>);
            return new PagedResultDto<SavingsAccountDto>(page, size, total, mapped);
        }
    }
}
