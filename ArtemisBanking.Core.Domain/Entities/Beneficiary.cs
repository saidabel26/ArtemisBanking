using ArtemisBanking.Core.Domain.Common;
using ArtemisBanking.Core.Domain.Common.Enums;

namespace ArtemisBanking.Core.Domain.Entities
{
    public class Beneficiary : BasicEntity
    {
        public string OwnerUserId { get; set; } = string.Empty;
        public string AccountNumberDestino { get; set; } = string.Empty;
        public string NombreBeneficiarioCache { get; set; } = string.Empty;
        public string ApellidoBeneficiarioCache { get; set; } = string.Empty;
    }
}
