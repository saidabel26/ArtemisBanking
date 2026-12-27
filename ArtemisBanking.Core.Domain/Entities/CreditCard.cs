using ArtemisBanking.Core.Domain.Common;
using ArtemisBanking.Core.Domain.Common.Enums;

namespace ArtemisBanking.Core.Domain.Entities
{
    public class CreditCard : BasicEntity
    {
        public string Numero { get; set; } = string.Empty;
        public decimal Limite { get; set; }
        public decimal MontoAdeudado { get; set; }
        public string FechaExpiracion { get; set; } = string.Empty;
        public string CvcHash { get; set; } = string.Empty;
        public CreditCardStatus Estado { get; set; } = CreditCardStatus.Activa;
        public string ClienteId { get; set; } = string.Empty;
        public string AdminAsignadorId { get; set; } = string.Empty;
        public ICollection<CreditCardConsumption> Consumos { get; set; } = new List<CreditCardConsumption>();
    }
}
