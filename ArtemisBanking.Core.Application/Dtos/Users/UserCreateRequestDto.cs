namespace ArtemisBanking.Core.Application.Dtos
{
    public class UserCreateRequestDto : BasicDto
    {
        public string UserName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Cedula { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public bool Active { get; set; }
        public string? CommerceName { get; set; }
        public string? CommerceLogoUrl { get; set; }
        // New fields for API contract
        public string Password { get; set; } = string.Empty;
        public string ConfirmPassword { get; set; } = string.Empty;
        public decimal? InitialAmount { get; set; }
        public string? CommerceId { get; set; }
    }
}
