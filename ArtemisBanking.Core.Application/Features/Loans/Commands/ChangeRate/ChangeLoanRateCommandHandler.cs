using ArtemisBanking.Core.Application.Features.Loans.Commands.ChangeRate;
using ArtemisBanking.Core.Application.Interfaces;
using ArtemisBanking.Core.Domain.Common.Enums;
using ArtemisBanking.Core.Domain.Interfaces;
using MediatR;

namespace ArtemisBanking.Core.Application.Features.Loans.Commands.ChangeRate
{
    public class ChangeLoanRateCommandHandler : IRequestHandler<ChangeLoanRateCommand>
    {
        private readonly ILoanRepository _loans;
        private readonly ILoanAmortizationService _amortization;
        private readonly IUnitOfWork _uow;
        private readonly OperationNotice _notice;
        public ChangeLoanRateCommandHandler(ILoanRepository loans, ILoanAmortizationService amortization, IUnitOfWork uow, OperationNotice notice)
        { _loans = loans; _amortization = amortization; _uow = uow; _notice = notice;  }

        public async Task Handle(ChangeLoanRateCommand request, CancellationToken cancellationToken)
        {
            var loan = await _loans.GetByNumberAsync(request.LoanNumber) ?? throw new InvalidOperationException("Préstamo no encontrado");
            if (loan.Estado != LoanStatus.Activo) throw new InvalidOperationException("Préstamo completado");
            if (request.NuevaTasaAnual <= 0) throw new InvalidOperationException("Tasa inválida");

            // Recalcular solo cuotas futuras (fecha pago programada > hoy y no pagadas)
            var futuras = loan.Cuotas.Where(c => !c.Pagada && c.FechaPagoProgramada.Date > DateTime.UtcNow.Date).OrderBy(c => c.NumeroCuota).ToList();
            if (futuras.Any())
            {
                var mesesRestantes = futuras.Count;
                // Valor presente de las cuotas futuras a la tasa anterior, sin volver a financiar intereses.
                var factor = 1m + (decimal)loan.InteresAnual / 1200m;
                var capitalPendiente = 0m;
                for (var i = futuras.Count - 1; i >= 0; i--)
                    capitalPendiente = (capitalPendiente + futuras[i].ValorCuota - futuras[i].MontoPagadoAcumulado) / factor;
                var nuevaSchedule = _amortization.GenerateSchedule(capitalPendiente, request.NuevaTasaAnual, mesesRestantes, DateTime.UtcNow);
                // Map nuevaSchedule valores a las cuotas futuras originales (solo reemplazar ValorCuota)
                for (int i = 0; i < futuras.Count && i < nuevaSchedule.Count; i++)
                {
                    futuras[i].ValorCuota = futuras[i].MontoPagadoAcumulado + nuevaSchedule[i].ValorCuota;
                }
            }

            loan.InteresAnual = request.NuevaTasaAnual;
            await _loans.UpdateAsync(loan);
            await _uow.SaveChangesAsync();

            
            var proximaCuota = loan.Cuotas.Where(c => !c.Pagada).OrderBy(c => c.FechaPagoProgramada).FirstOrDefault();
            var montoProxima = proximaCuota?.ValorCuota ?? 0;
            await _notice.SendAsync(loan.ClienteId, "Actualización de tasa de préstamo",
                $"Su préstamo {loan.Numero} ha sido actualizado a una nueva tasa anual de {loan.InteresAnual:F2}%. La próxima cuota será de RD${montoProxima:F2}.");
        }
    }
}
