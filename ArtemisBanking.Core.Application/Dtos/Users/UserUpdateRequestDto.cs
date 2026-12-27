namespace ArtemisBanking.Core.Application.Dtos
{
    public class UserUpdateRequestDto : BasicDto
    {
        public string Email { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Cedula { get; set; } = string.Empty;
        public bool Active { get; set; }
        // Optional additional amount to add to client's principal account
        public decimal? AdditionalAmount { get; set; }
    }
}
