namespace ArtemisBanking.Core.Application.Interfaces
{
    public interface IUserService
    {
        Task<int> GetActiveClientCountAsync();
    }
}
