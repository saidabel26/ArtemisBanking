using System.Threading.Tasks;
using ArtemisBanking.Core.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ArtemisBanking.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminDashboardController : Controller
    {
        private readonly IDashboardService _dashboard;
        public AdminDashboardController(IDashboardService dashboard) { _dashboard = dashboard; }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var s = await _dashboard.GetAdminSummaryAsync();
            var vm = new AdminDashboardViewModel
            {
                TotalTransacciones = s.totalTransacciones,
                TransaccionesHoy = s.transaccionesHoy,
                PagosHoy = s.pagosHoy,
                PagosTotal = s.pagosTotal,
                ClientesActivos = s.clientesActivos,
                ClientesInactivos = s.clientesInactivos,
                TotalProductos = s.totalProductos,
                PrestamosVigentes = s.prestamosVigentes,
                TarjetasActivas = s.tarjetasActivas,
                CuentasActivas = s.cuentasActivas,
                DeudaPromedio = s.deudaPromedio
            };
            return View(vm);
        }
    }

    public class AdminDashboardViewModel
    {
        public int TotalTransacciones { get; set; }
        public int TransaccionesHoy { get; set; }
        public int PagosHoy { get; set; }
        public int PagosTotal { get; set; }
        public int ClientesActivos { get; set; }
        public int ClientesInactivos { get; set; }
        public int TotalProductos { get; set; }
        public int PrestamosVigentes { get; set; }
        public int TarjetasActivas { get; set; }
        public int CuentasActivas { get; set; }
        public decimal DeudaPromedio { get; set; }
    }
}
