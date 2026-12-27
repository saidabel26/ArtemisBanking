using ArtemisBanking.Core.Domain.Common;

namespace ArtemisBanking.Core.Domain.Entities
{
    public class PaymentLog : BasicEntity
    {
        public Guid CreditCardId { get; set; }
        public string CommerceName { get; set; } = string.Empty;
        public decimal Monto { get; set; }
        public DateTime Fecha { get; set; } = DateTime.UtcNow;
        public string Ultimos4Tarjeta { get; set; } = string.Empty;
        public string Estado { get; set; } = string.Empty;
        public int CommerceId { get; set; }
    }
}
