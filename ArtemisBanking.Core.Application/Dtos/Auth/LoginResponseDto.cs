using System.Collections.Generic;

namespace ArtemisBanking.Core.Application.Dtos
{
    public class LoginResponseDto
    {
        public string Id { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public bool IsVerified { get; set; }
        public List<string> Roles { get; set; } = new();
        public bool HasError { get; set; }
        public List<string> Errors { get; set; } = new();
    }
}
