using ArtemisBanking.Core.Application.Interfaces;
using MediatR;

namespace ArtemisBanking.Core.Application.Features.Users.Commands.Delete
{
    public class ChangeUserStatusCommandHandler : IRequestHandler<ChangeUserStatusCommand>
    {
        private readonly IIdentityService _identity;
        public ChangeUserStatusCommandHandler(IIdentityService identity) { _identity = identity; }
        public async Task Handle(ChangeUserStatusCommand request, CancellationToken cancellationToken)
        {
            await _identity.ChangeStatusAsync(request.Id, request.Active);
        }
    }
}
