using ArtemisBanking.Core.Application.Dtos;
using MediatR;

namespace ArtemisBanking.Core.Application.Features.Loans.Commands.Assign
{
    public record AssignLoanCommand(string ClientId, decimal Capital, double AnnualInterest, int TermMonths, string AdminId, bool Force = false) : IRequest<LoanResponseDto>;
}
