using System;
using System.Linq;
using System.Threading.Tasks;
using ArtemisBanking.Core.Application.Interfaces;
using ArtemisBanking.Core.Domain.Common.Enums;
using ArtemisBanking.Core.Domain.Interfaces;

namespace ArtemisBanking.Core.Application.Services
{
    internal class DashboardService : IDashboardService
    {
        private readonly ISavingsAccountRepository _accounts;
        private readonly ILoanRepository _loans;
        private readonly ICreditCardRepository _cards;
        private readonly ITransactionRepository _transactions;
        private readonly IIdentityService _identity;

        public DashboardService(ISavingsAccountRepository accounts, ILoanRepository loans, ICreditCardRepository cards, ITransactionRepository transactions, IIdentityService identity)
        { _accounts = accounts; _loans = loans; _cards = cards; _transactions = transactions; _identity = identity; }

        public async Task<(int totalTransacciones, int transaccionesHoy, int pagosHoy, int pagosTotal, int clientesActivos, int clientesInactivos, int totalProductos, int prestamosVigentes, int tarjetasActivas, int cuentasActivas, decimal deudaPromedio)> GetAdminSummaryAsync()
        {
            var today = DateTime.UtcNow.Date;

            // Productos activos
            var cuentas = (await _accounts.GetAllAsync()).Where(a => a.Estado == AccountStatus.Activa).ToList();
            var prestamos = (await _loans.GetAllAsync()).Where(l => l.Estado == LoanStatus.Activo).ToList();
            var tarjetas = (await _cards.GetAllAsync()).Where(c => c.Estado == CreditCardStatus.Activa).ToList();

            var cuentasActivas = cuentas.Count;
            var prestamosVigentes = prestamos.Count;
            var tarjetasActivas = tarjetas.Count;
            var totalProductos = cuentasActivas + prestamosVigentes + tarjetasActivas;

            // Deuda promedio
            var deudaTc = tarjetas.Sum(c => (decimal)c.MontoAdeudado);
            var deudaPrestamos = prestamos.Sum(l => l.Cuotas.Where(c => !c.Pagada).Sum(c => (decimal)(c.ValorCuota - c.MontoPagadoAcumulado)));
            var clientesConProductos = cuentas.Select(a => a.UserId).Distinct().Count();
            var deudaPromedio = clientesConProductos > 0 ? (deudaTc + deudaPrestamos) / clientesConProductos : 0m;

            var (clientesActivos, clientesInactivos) = await _identity.CountClientsAsync();

            // Transacciones y pagos
            var totalTransacciones = await _transactions.CountAsync();
            var transaccionesHoy = await _transactions.CountAsync(today);
            var pagosTotal = await _transactions.CountPaymentsAsync();
            var pagosHoy = await _transactions.CountPaymentsAsync(today);

            return (totalTransacciones, transaccionesHoy, pagosHoy, pagosTotal, clientesActivos, clientesInactivos, totalProductos, prestamosVigentes, tarjetasActivas, cuentasActivas, Math.Round(deudaPromedio, 2));
        }
    }
}
