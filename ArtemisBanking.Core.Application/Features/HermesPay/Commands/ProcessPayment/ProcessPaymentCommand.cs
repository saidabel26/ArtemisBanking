using ArtemisBanking.Core.Application.Dtos;
using MediatR;

namespace ArtemisBanking.Core.Application.Features.HermesPay.Commands.ProcessPayment
{
    public record ProcessPaymentCommand(string CommerceId, ProcessPaymentRequestDto Request, string? UserRoleFromToken, string? UserIdFromToken) : IRequest;
}
