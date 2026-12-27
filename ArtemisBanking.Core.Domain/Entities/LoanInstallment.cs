using ArtemisBanking.Core.Domain.Common;

namespace ArtemisBanking.Core.Domain.Entities
{
    public class LoanInstallment : BasicEntity
    {
        public Guid LoanId { get; set; }
        public Loan? Loan { get; set; }
        public int NumeroCuota { get; set; }
        public DateTime FechaPagoProgramada { get; set; }
        public decimal ValorCuota { get; set; }
        public bool Pagada { get; set; }
        public bool Atrasada { get; set; }
        public DateTime? FechaPagoReal { get; set; }
        public decimal MontoPagadoAcumulado { get; set; }
    }
}
