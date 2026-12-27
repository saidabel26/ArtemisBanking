using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ArtemisBanking.Infrastructure.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;
using ArtemisBanking.Infrastructure.Persistence.Repositories;
using ArtemisBanking.Core.Domain.Interfaces;

namespace ArtemisBanking.Infrastructure.Persistence
{
    public static class ServicesRegistration
    {
        public static IServiceCollection AddPersistenceInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Falta DefaultConnection");
            services.AddDbContext<AppDbContext>(options => options.UseSqlServer(connectionString));

            services.AddScoped<ISavingsAccountRepository, SavingsAccountRepository>();
            services.AddScoped<ILoanRepository, LoanRepository>();
            services.AddScoped<ICreditCardRepository, CreditCardRepository>();
            services.AddScoped<ICommerceRepository, CommerceRepository>();
            services.AddScoped<ITransactionRepository, TransactionRepository>();
            services.AddScoped<IPaymentLogRepository, PaymentLogRepository>();
            services.AddScoped<IBeneficiaryRepository, BeneficiaryRepository>();
            services.AddScoped<ITellerOperationLogRepository, TellerOperationLogRepository>();
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped<Core.Application.Interfaces.ILoanAmortizationService, LoanAmortizationService>();
            services.AddScoped<Core.Application.Interfaces.IUniqueNumberGenerator, UniqueNumberGenerator>();
            services.AddScoped<Core.Application.Interfaces.IRiskAssessmentService, RiskAssessmentService>();
            return services;
        }
    }
}
