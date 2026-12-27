using ArtemisBanking.Core.Application.Dtos;
using ArtemisBanking.Core.Application.Interfaces;
using MediatR;
using AutoMapper;

namespace ArtemisBanking.Core.Application.Features.Loans.Commands.Assign
{
    public class AssignLoanCommandHandler : IRequestHandler<AssignLoanCommand, LoanResponseDto>
    {
        private readonly ILoanService _loanService;
        private readonly IMapper _mapper;
        private readonly IIdentityService _identity;
        public AssignLoanCommandHandler(IIdentityService identity, ILoanService loanService, IMapper mapper)
        { _identity = identity; _loanService = loanService; _mapper = mapper; }

        public async Task<LoanResponseDto> Handle(AssignLoanCommand request, CancellationToken cancellationToken)
        {
            var client = await _identity.GetByIdAsync(request.ClientId);
            if (client is null || !client.Active || !client.Roles.Contains("Client"))
                throw new InvalidOperationException("Selecciona un cliente activo.");
            var loan = await _loanService.RequestLoanAsync(request.ClientId, request.Capital, request.AnnualInterest, request.TermMonths, request.AdminId, bypassRisk: request.Force);
            return _mapper.Map<LoanResponseDto>(loan);
        }
    }
}
