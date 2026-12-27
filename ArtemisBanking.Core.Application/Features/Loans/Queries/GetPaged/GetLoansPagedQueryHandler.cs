using AutoMapper;
using ArtemisBanking.Core.Application.Dtos;
using ArtemisBanking.Core.Domain.Common.Enums;
using ArtemisBanking.Core.Domain.Interfaces;
using MediatR;

namespace ArtemisBanking.Core.Application.Features.Loans.Queries.GetPaged
{
    public class GetLoansPagedQueryHandler : IRequestHandler<GetLoansPagedQuery, (IEnumerable<LoanResponseDto> Items, int Page, int Size, int Total)>
    {
        private readonly ILoanRepository _repo;
        private readonly IMapper _mapper;
        private readonly Interfaces.IIdentityService _identity;
        public GetLoansPagedQueryHandler(ILoanRepository repo, IMapper mapper, Interfaces.IIdentityService identity) { _identity = identity; _repo = repo; _mapper = mapper; }
        public async Task<(IEnumerable<LoanResponseDto> Items, int Page, int Size, int Total)> Handle(GetLoansPagedQuery request, CancellationToken cancellationToken)
        {
            var page = request.Page < 1 ? 1 : request.Page; var size = request.Size < 1 ? 20 : request.Size > 200 ? 200 : request.Size;
            LoanStatus? status = null;
            if (Enum.TryParse<LoanStatus>(request.Estado ?? string.Empty, true, out var st)) status = st;
            string? client = null;
            if (!string.IsNullOrWhiteSpace(request.Cedula))
            {
                client = await _identity.GetUserIdByCedulaAsync(request.Cedula);
                if (client is null) return (Array.Empty<LoanResponseDto>(), page, size, 0);
            }
            var (items, total) = await _repo.GetPagedAsync(page, size, status, client);
            var mapped = items.Select(_mapper.Map<LoanResponseDto>);
            return (mapped, page, size, total);
        }
    }
}
