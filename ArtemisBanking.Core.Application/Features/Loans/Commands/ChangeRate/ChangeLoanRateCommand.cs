using MediatR;

namespace ArtemisBanking.Core.Application.Features.Loans.Commands.ChangeRate
{
    public record ChangeLoanRateCommand(string LoanNumber, double NuevaTasaAnual) : IRequest;
}
