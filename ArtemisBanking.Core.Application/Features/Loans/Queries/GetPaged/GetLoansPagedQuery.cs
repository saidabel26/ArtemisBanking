using ArtemisBanking.Core.Application.Dtos;
using MediatR;

namespace ArtemisBanking.Core.Application.Features.Loans.Queries.GetPaged
{
    public record GetLoansPagedQuery(int Page, int Size, string? Estado, string? Cedula) : IRequest<(IEnumerable<LoanResponseDto> Items, int Page, int Size, int Total)>;
}
