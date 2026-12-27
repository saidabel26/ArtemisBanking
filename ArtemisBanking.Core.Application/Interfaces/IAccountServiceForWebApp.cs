using System.Threading.Tasks;
using ArtemisBanking.Core.Application.Dtos;

namespace ArtemisBanking.Core.Application.Interfaces
{
    public interface IAccountServiceForWebApp
    {
        Task<LoginResponseDto> AuthenticateAsync(LoginDto loginDto);
        Task SignOutAsync();
    }
}
