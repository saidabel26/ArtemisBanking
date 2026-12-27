namespace ArtemisBanking.Core.Application.Dtos
{
    public class UserResponseDto : BasicDto
    {
        public string Id { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Cedula { get; set; } = string.Empty;
        public bool Active { get; set; }
        public string[] Roles { get; set; } = Array.Empty<string>();
        public decimal TotalDebt { get; set; } // Deuda total del cliente (préstamos + tarjetas)
    }
}
