using ArtemisBanking.Core.Application.Dtos;
using ArtemisBanking.Core.Application.Dtos.Common;
using ArtemisBanking.Core.Application.Interfaces;
using MediatR;

namespace ArtemisBanking.Core.Application.Features.Users.Queries.GetAll
{
    public class GetAllUsersQueryHandler : IRequestHandler<GetAllUsersQuery, PagedResultDto<UserResponseDto>>
    {
        private readonly IIdentityService _identity;
        public GetAllUsersQueryHandler(IIdentityService identity) { _identity = identity; }
        public Task<PagedResultDto<UserResponseDto>> Handle(GetAllUsersQuery request, CancellationToken cancellationToken)
            => _identity.GetUsersAsync(request.Page, request.Size, request.Role, request.Cedula);
    }
}
