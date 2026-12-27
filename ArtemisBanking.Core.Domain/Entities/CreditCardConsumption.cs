using ArtemisBanking.Core.Domain.Common;
using ArtemisBanking.Core.Domain.Common.Enums;

namespace ArtemisBanking.Core.Domain.Entities
{
    public class CreditCardConsumption : BasicEntity
    {
        public Guid CreditCardId { get; set; }
        public CreditCard? CreditCard { get; set; }
        public DateTime Fecha { get; set; } = DateTime.UtcNow;
        public decimal Monto { get; set; }
        public string ComercioNombreOAvance { get; set; } = string.Empty;
        public ConsumptionState Estado { get; set; } = ConsumptionState.Aprobado;
    }
}
