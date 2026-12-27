namespace ArtemisBanking.Core.Domain.Interfaces
{
    public interface IUserExtendedRepository
    {
        Task<bool> UserNameExistsAsync(string userName);
        Task<bool> EmailExistsAsync(string email);
        Task<int> GetActiveClientCountAsync();
    }
}
