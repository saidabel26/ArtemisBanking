using ArtemisBanking.Core.Domain.Common;
using ArtemisBanking.Core.Domain.Common.Enums;

namespace ArtemisBanking.Core.Domain.Entities
{
    public class Loan : BasicEntity
    {
        public string Numero { get; set; } = string.Empty;
        public decimal MontoCapital { get; set; }
        public double InteresAnual { get; set; }
        public int PlazoMeses { get; set; }
        public LoanStatus Estado { get; set; } = LoanStatus.Activo;
        public string ClienteId { get; set; } = string.Empty;
        public string AdminAsignadorId { get; set; } = string.Empty;
        public ICollection<LoanInstallment> Cuotas { get; set; } = new List<LoanInstallment>();
    }
}
