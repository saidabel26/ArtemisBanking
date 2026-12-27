using ArtemisBanking.Core.Application.Interfaces;
using MediatR;

namespace ArtemisBanking.Core.Application.Features.Users.Commands.Update
{
    public class UpdateUserCommandHandler : IRequestHandler<UpdateUserCommand>
    {
        private readonly IIdentityService _identity;
        public UpdateUserCommandHandler(IIdentityService identity) { _identity = identity; }
        public async Task Handle(UpdateUserCommand request, CancellationToken cancellationToken)
        {
            await _identity.UpdateAsync(request.Id, request.Request);
        }
    }
}
