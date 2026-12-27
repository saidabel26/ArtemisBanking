using ArtemisBanking.Core.Application.Interfaces;
using ArtemisBanking.Core.Domain.Common.Enums;
using ArtemisBanking.Core.Domain.Entities;
using ArtemisBanking.Core.Domain.Interfaces; // agregado

namespace ArtemisBanking.Core.Application.Services
{
    internal class LoanService : ILoanService
    {
        private readonly ILoanRepository _loans;
        private readonly ILoanAmortizationService _amortization;
        private readonly IRiskAssessmentService _risk;
        private readonly IUniqueNumberGenerator _numbers;
        private readonly IUnitOfWork _uow;
        private readonly ISavingsAccountRepository _accounts;
        private readonly ITransactionRepository _transactions;
        private readonly OperationNotice _notice;
        public LoanService(ILoanRepository loans, ILoanAmortizationService amortization, IRiskAssessmentService risk, IUniqueNumberGenerator numbers, IUnitOfWork uow,
            ISavingsAccountRepository accounts, ITransactionRepository transactions, OperationNotice notice)
        { _loans = loans; _amortization = amortization; _risk = risk; _numbers = numbers; _uow = uow; _accounts = accounts; _transactions = transactions; _notice = notice; }

        public async Task<Loan> RequestLoanAsync(string clientId, decimal capital, double interesAnual, int plazoMeses, string adminId, bool bypassRisk = false)
        {
            OperationRules.Amount(capital);
            if (!double.IsFinite(interesAnual) || interesAnual <= 0) throw new InvalidOperationException("Tasa inválida");
            

            if (plazoMeses % 6 != 0 || plazoMeses < 6 || plazoMeses > 60)
                throw new InvalidOperationException("El plazo debe ser múltiplo de 6 meses (6, 12, 18, 24, 30, 36, 42, 48, 54 o 60)");
            
            var schedule = _amortization.GenerateSchedule(capital, interesAnual, plazoMeses, DateTime.UtcNow);
            var totalInteres = schedule.Sum(c => c.ValorCuota) - capital;
            var totalConInteres = capital + totalInteres;
            if (!bypassRisk && await _risk.IsHighRiskAsync(clientId, totalConInteres)) throw new InvalidOperationException("Cliente de alto riesgo");
            var numero = await _numbers.GenerateUniqueAccountOrLoanNumberAsync();
            var loan = new Loan
            {
                Numero = numero,
                MontoCapital = capital,
                InteresAnual = interesAnual,
                PlazoMeses = plazoMeses,
                Estado = LoanStatus.Activo,
                ClienteId = clientId,
                AdminAsignadorId = adminId,
                Cuotas = schedule
            };
            await _loans.AddAsync(loan);

            // Depositar capital a la cuenta principal activa del cliente
            var cuentasCliente = await _accounts.GetByUserAsync(clientId);
            var principal = cuentasCliente.FirstOrDefault(a => a.EsPrincipal && a.Estado == AccountStatus.Activa)
                ?? throw new InvalidOperationException("Cuenta principal activa no encontrada para el cliente");
            principal.Balance += capital;
            await _accounts.UpdateAsync(principal);

            await _transactions.AddAsync(new Transaction
            {
                SavingsAccountId = principal.Id,
                Monto = capital,
                Tipo = TransactionType.Credito,
                Beneficiario = principal.NumeroCuenta,
                Origen = $"DESEMBOLSO PRESTAMO {numero}",
                Estado = TransactionState.Aprobada
            });

            await _uow.SaveChangesAsync();

            var cuotaMensual = schedule.First().ValorCuota;
            await _notice.SendAsync(clientId, "Préstamo aprobado",
                $"Monto: RD$ {capital:F2}. Plazo: {plazoMeses} meses. Tasa anual: {interesAnual:F2}%. Cuota mensual: RD$ {cuotaMensual:F2}.");
            return loan;
        }

        public async Task<decimal> PayInstallmentAsync(string loanNumber, int cuotaNumero, decimal amount, Operator actor)
        {
            if (amount <= 0) throw new InvalidOperationException("Monto inválido");
            var loan = await _loans.GetByNumberAsync(loanNumber) ?? throw new InvalidOperationException("Préstamo no encontrado");
            actor.RequireOwner(loan.ClienteId);
            OperationRules.Amount(amount);
            if (loan.Estado != LoanStatus.Activo || !loan.Cuotas.Any(c => !c.Pagada))
                throw new InvalidOperationException("No hay cuotas pendientes.");
            var remaining = amount;

            if (cuotaNumero <= 0)
            {
                // Aplicar a próximas cuotas no pagadas, en orden, hasta agotar el monto
                var pendientes = loan.Cuotas.Where(c => !c.Pagada).OrderBy(c => c.NumeroCuota).ToList();
                foreach (var c in pendientes)
                {
                    if (remaining <= 0) break;
                    var restante = c.ValorCuota - c.MontoPagadoAcumulado;
                    if (restante <= 0) { c.Pagada = true; if (!c.FechaPagoReal.HasValue) c.FechaPagoReal = DateTime.UtcNow; continue; }
                    var pago = Math.Min(restante, remaining);
                    c.MontoPagadoAcumulado += pago;
                    remaining -= pago;
                    if (c.MontoPagadoAcumulado >= c.ValorCuota)
                    {
                        c.Pagada = true;
                        c.FechaPagoReal = DateTime.UtcNow;
                    }
                }
            }
            else
            {
                var cuota = loan.Cuotas.FirstOrDefault(c => c.NumeroCuota == cuotaNumero) ?? throw new InvalidOperationException("Cuota no encontrada");
                if (cuota.Pagada) throw new InvalidOperationException("Cuota ya pagada");
                cuota.MontoPagadoAcumulado += remaining;
                if (cuota.MontoPagadoAcumulado >= cuota.ValorCuota)
                {
                    remaining = cuota.MontoPagadoAcumulado - cuota.ValorCuota;
                    cuota.MontoPagadoAcumulado = cuota.ValorCuota;
                    cuota.Pagada = true;
                    cuota.FechaPagoReal = DateTime.UtcNow;
                }
                else
                {
                    remaining = 0;
                }
            }

            foreach (var item in loan.Cuotas.Where(c => c.Pagada)) item.Atrasada = false;
            if (loan.Cuotas.All(c => c.Pagada)) loan.Estado = LoanStatus.Completado;
            // El manejador guarda las cuotas y los movimientos en una sola transacción.
            await _loans.UpdateAsync(loan);
            return remaining; // sobrante que debe devolver el caller
        }
    }
}
