using ArtemisBanking.Core.Domain.Common;
using ArtemisBanking.Core.Domain.Common.Enums;

namespace ArtemisBanking.Core.Domain.Entities
{
    public class SavingsAccount : BasicEntity
    {
        public string NumeroCuenta { get; set; } = string.Empty;
        public decimal Balance { get; set; }
        public AccountType TipoCuenta { get; set; }
        public AccountStatus Estado { get; set; } = AccountStatus.Activa;
        public string UserId { get; set; } = string.Empty;
        public bool EsPrincipal => TipoCuenta == AccountType.Principal;
    }
}
