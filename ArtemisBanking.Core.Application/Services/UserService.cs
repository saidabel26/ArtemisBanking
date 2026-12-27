using ArtemisBanking.Core.Application.Interfaces;

namespace ArtemisBanking.Core.Application.Services;

internal class UserService(IIdentityService identity) : IUserService
{
    public async Task<int> GetActiveClientCountAsync() => (await identity.CountClientsAsync()).Active;
}
