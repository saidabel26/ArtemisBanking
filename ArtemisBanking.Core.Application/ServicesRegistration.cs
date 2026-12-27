using Microsoft.Extensions.DependencyInjection;
using ArtemisBanking.Core.Application.Interfaces;
using ArtemisBanking.Core.Application.Services;
using MediatR;
using System.Reflection;

namespace ArtemisBanking.Core.Application
{
    public static class ServicesRegistration
    {
        public static IServiceCollection AddCoreApplication(this IServiceCollection services)
        {
            services.AddScoped<OperationNotice>();
            services.AddScoped<IAccountService, AccountService>();
            services.AddScoped<ILoanService, LoanService>();
            services.AddScoped<ICreditCardService, CreditCardService>();
            services.AddScoped<ITransactionService, TransactionService>();
            services.AddScoped<IPaymentService, PaymentService>();
            services.AddScoped<ICommerceService, CommerceService>();
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IDashboardService, DashboardService>();

            services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(ServicesRegistration).Assembly));
            services.AddAutoMapper(_ => { }, Assembly.GetExecutingAssembly());
            return services;
        }
    }
}
