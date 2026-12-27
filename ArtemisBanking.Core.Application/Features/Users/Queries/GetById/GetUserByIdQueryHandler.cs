using ArtemisBanking.Core.Application.Dtos;
using ArtemisBanking.Core.Application.Interfaces;
using MediatR;

namespace ArtemisBanking.Core.Application.Features.Users.Queries.GetById
{
    public class GetUserByIdQueryHandler : IRequestHandler<GetUserByIdQuery, UserResponseDto?>
    {
        private readonly IIdentityService _identity;
        public GetUserByIdQueryHandler(IIdentityService identity) { _identity = identity; }
        public Task<UserResponseDto?> Handle(GetUserByIdQuery request, CancellationToken cancellationToken)
            => _identity.GetByIdAsync(request.Id);
    }
}
