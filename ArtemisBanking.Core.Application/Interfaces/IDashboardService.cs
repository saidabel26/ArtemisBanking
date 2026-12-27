using System.Threading.Tasks;

namespace ArtemisBanking.Core.Application.Interfaces
{
    public interface IDashboardService
    {
        Task<(int totalTransacciones, int transaccionesHoy, int pagosHoy, int pagosTotal, int clientesActivos, int clientesInactivos, int totalProductos, int prestamosVigentes, int tarjetasActivas, int cuentasActivas, decimal deudaPromedio)> GetAdminSummaryAsync();
    }
}
