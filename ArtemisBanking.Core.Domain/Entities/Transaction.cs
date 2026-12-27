using ArtemisBanking.Core.Domain.Common;
using ArtemisBanking.Core.Domain.Common.Enums;

namespace ArtemisBanking.Core.Domain.Entities
{
    public class Transaction : BasicEntity
    {
        public DateTime Fecha { get; set; } = DateTime.UtcNow;
        public decimal Monto { get; set; }
        public TransactionType Tipo { get; set; }
        public string Beneficiario { get; set; } = string.Empty;
        public string Origen { get; set; } = string.Empty;
        public TransactionState Estado { get; set; } = TransactionState.Aprobada;
        public Guid SavingsAccountId { get; set; }
        public SavingsAccount? SavingsAccount { get; set; }
    }
}
