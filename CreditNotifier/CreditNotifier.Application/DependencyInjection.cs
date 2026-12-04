using CreditNotifier.Application.Interfaces;
using CreditNotifier.Application.Services;
using CreditNotifier.Application.Validation;
using Microsoft.Extensions.DependencyInjection;

namespace CreditNotifier.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddScoped<CreditNumberValidator>();
            services.AddScoped<SendMessageValidator>();
            services.AddScoped<PageQueryValidator>();
            services.AddScoped<ICreditNotificationService, CreditNotificationService>();
            return services;
        }
    }
}
