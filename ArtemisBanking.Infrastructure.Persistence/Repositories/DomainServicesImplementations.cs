using System.Security.Cryptography;
using System.Text;
using ArtemisBanking.Core.Application.Interfaces;
using ArtemisBanking.Core.Domain.Entities;
using ArtemisBanking.Infrastructure.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace ArtemisBanking.Infrastructure.Persistence.Repositories
{
    internal class LoanAmortizationService : ILoanAmortizationService
    {
        public List<LoanInstallment> GenerateSchedule(decimal capital, double interesAnual, int plazoMeses, DateTime fechaCreacion)
        {
            var cuotas = new List<LoanInstallment>();
            if (capital <= 0 || interesAnual <= 0 || plazoMeses <= 0) return cuotas;
            decimal rate = (decimal)interesAnual / 1200m;
            decimal factor = 1m;
            for (int month = 0; month < plazoMeses; month++) factor *= 1m + rate;
            if (factor == 1m) throw new InvalidOperationException("Tasa demasiado pequeña.");
            decimal cuota = decimal.Round(capital * rate * factor / (factor - 1m), 2, MidpointRounding.AwayFromZero);
            if (cuota <= 0) throw new InvalidOperationException("La cuota debe ser de al menos un centavo.");
            var saldo = capital;
            for (int i = 1; i <= plazoMeses; i++)
            {
                var interes = decimal.Round(saldo * rate, 2, MidpointRounding.AwayFromZero);
                var pago = i == plazoMeses ? saldo + interes : cuota;
                if (pago <= interes) throw new InvalidOperationException("El capital es insuficiente para este plazo.");
                saldo -= pago - interes;
                cuotas.Add(new LoanInstallment
                {
                    NumeroCuota = i,
                    FechaPagoProgramada = fechaCreacion.AddMonths(i),
                    ValorCuota = pago
                });
            }
            return cuotas;
        }
    }

    internal class UniqueNumberGenerator : IUniqueNumberGenerator
    {
        private readonly AppDbContext _context;
        public UniqueNumberGenerator(AppDbContext context) => _context = context;

        public async Task<string> GenerateUniqueAccountOrLoanNumberAsync()
        {
            string number;
            do
            {
                number = RandomNumberString(9);
            } while (await _context.SavingsAccounts.AnyAsync(x => x.NumeroCuenta == number) || await _context.Loans.AnyAsync(x => x.Numero == number));
            return number;
        }

        public async Task<string> GenerateUniqueCreditCardNumberAsync()
        {
            string number;
            do
            {
                number = RandomNumberString(16);
            } while (await _context.CreditCards.AnyAsync(x => x.Numero == number));
            return number;
        }

        public string GenerateCvcHash(string plain3Digits)
        {
            using var sha = SHA256.Create();
            var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(plain3Digits));
            return Convert.ToHexString(bytes);
        }

        private static string RandomNumberString(int length)
        {
            var rnd = RandomNumberGenerator.Create();
            var bytes = new byte[length];
            rnd.GetBytes(bytes);
            var sb = new StringBuilder(length);
            foreach (var b in bytes)
            {
                sb.Append((b % 10).ToString());
            }
            return sb.ToString();
        }
    }

    internal class RiskAssessmentService : IRiskAssessmentService
    {
        private readonly AppDbContext _context;
        public RiskAssessmentService(AppDbContext context) => _context = context;

        public async Task<decimal> GetAverageClientDebtAsync()
        {
            var clients = await _context.SavingsAccounts.Select(x => x.UserId).Distinct().ToListAsync();
            if (!clients.Any()) return 0m;
            decimal totalDebt = 0m;
            foreach (var clientId in clients)
            {
                totalDebt += await GetClientTotalDebtAsync(clientId);
            }
            return totalDebt / clients.Count;
        }

        public async Task<decimal> GetClientTotalDebtAsync(string clientId)
        {
            // Deuda de préstamos: suma de cuotas pendientes (capital + intereses)
            var loansDebt = await _context.Loans
                .Where(l => l.ClienteId == clientId && l.Estado == Core.Domain.Common.Enums.LoanStatus.Activo)
                .SelectMany(l => l.Cuotas.Where(c => !c.Pagada))
                .SumAsync(c => c.ValorCuota - c.MontoPagadoAcumulado);
            
            // Deuda de tarjetas de crédito
            var cardsDebt = await _context.CreditCards
                .Where(c => c.ClienteId == clientId && c.Estado == Core.Domain.Common.Enums.CreditCardStatus.Activa)
                .SumAsync(c => c.MontoAdeudado);
            
            return loansDebt + cardsDebt;
        }

        public async Task<bool> IsHighRiskAsync(string clientId, decimal nuevoPrestamoTotalConInteres)
        {
            var promedio = await GetAverageClientDebtAsync();
            var actual = await GetClientTotalDebtAsync(clientId);
            return actual > promedio || (actual + nuevoPrestamoTotalConInteres) > promedio;
        }
    }
}
