using ArtemisBanking.Core.Domain.Common;

namespace ArtemisBanking.Core.Domain.Entities
{
    public class TellerOperationLog : BasicEntity
    {
        public string TellerUserId { get; set; } = string.Empty;
        public DateTime Fecha { get; set; } = DateTime.UtcNow;
        public string TipoOperacion { get; set; } = string.Empty; // DEPOSITO, RETIRO, PAGO_TC, PAGO_PRESTAMO
        public decimal Monto { get; set; }
    }
}
