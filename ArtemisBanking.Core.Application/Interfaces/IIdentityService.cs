using ArtemisBanking.Core.Application.Dtos;
using ArtemisBanking.Core.Application.Dtos.Common;

namespace ArtemisBanking.Core.Application.Interfaces
{
    public interface IIdentityService
    {
        Task<PagedResultDto<UserResponseDto>> GetUsersAsync(int page, int size, string? role, string? cedula = null);
        Task<Dictionary<string, string>> GetNamesAsync(IEnumerable<string> ids);
        Task<(int Active, int Inactive)> CountClientsAsync();
        Task<UserResponseDto?> GetByIdAsync(string id);
        Task<UserResponseDto> CreateAsync(UserCreateRequestDto req);
        Task UpdateAsync(string id, UserUpdateRequestDto req);
        Task ChangeStatusAsync(string id, bool active);
        Task HandleCommerceStatusChangeAsync(string? commerceUserId, bool enabled);
        Task<string?> GetUserIdByCedulaAsync(string cedula);
        Task<string?> GetUserIdByUserNameAsync(string userName);
    }
}
