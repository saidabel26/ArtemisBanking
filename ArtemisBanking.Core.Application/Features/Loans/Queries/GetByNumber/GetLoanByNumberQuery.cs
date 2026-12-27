using ArtemisBanking.Core.Application.Dtos;
using MediatR;

namespace ArtemisBanking.Core.Application.Features.Loans.Queries.GetByNumber
{
    public record GetLoanByNumberQuery(string Number) : IRequest<LoanResponseDto?>;
}
