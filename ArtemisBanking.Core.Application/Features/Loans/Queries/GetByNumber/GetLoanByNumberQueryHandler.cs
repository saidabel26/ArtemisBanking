using ArtemisBanking.Core.Application.Dtos;
using MediatR;
using AutoMapper;
using ArtemisBanking.Core.Domain.Interfaces;

namespace ArtemisBanking.Core.Application.Features.Loans.Queries.GetByNumber
{
    public class GetLoanByNumberQueryHandler : IRequestHandler<GetLoanByNumberQuery, LoanResponseDto?>
    {
        private readonly ILoanRepository _loans;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _uow;
        public GetLoanByNumberQueryHandler(ILoanRepository loans, IMapper mapper, IUnitOfWork uow)
        { _loans = loans; _mapper = mapper; _uow = uow; }

        public async Task<LoanResponseDto?> Handle(GetLoanByNumberQuery request, CancellationToken cancellationToken)
        {
            var loan = await _loans.GetByNumberAsync(request.Number);
            if (loan == null) return null;

            // Actualización automática de cuotas vencidas
            var now = DateTime.UtcNow.Date;
            var changed = false;
            foreach (var c in loan.Cuotas.Where(c => !c.Pagada && c.FechaPagoProgramada.Date < now))
            {
                if (!c.Atrasada) { c.Atrasada = true; changed = true; }
            }
            if (changed)
            {
                await _loans.UpdateAsync(loan);
                await _uow.SaveChangesAsync();
            }

            return _mapper.Map<LoanResponseDto>(loan);
        }
    }
}
