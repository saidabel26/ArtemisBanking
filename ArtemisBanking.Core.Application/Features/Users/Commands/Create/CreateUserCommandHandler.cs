using ArtemisBanking.Core.Application.Dtos;
using ArtemisBanking.Core.Application.Interfaces;
using MediatR;

namespace ArtemisBanking.Core.Application.Features.Users.Commands.Create
{
    public class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, UserResponseDto>
    {
        private readonly IIdentityService _identity;
        public CreateUserCommandHandler(IIdentityService identity) { _identity = identity; }
        public Task<UserResponseDto> Handle(CreateUserCommand request, CancellationToken cancellationToken)
            => _identity.CreateAsync(request.Request);
    }
}
