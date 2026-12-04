using CreditNotifier.Application.Interfaces;
using CreditNotifier.Infrastucture.Data;
using CreditNotifier.Infrastucture.MessageBird;
using CreditNotifier.Infrastucture.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CreditNotifier.Infrastucture
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<CreditNotifierDbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("CreditNotifier")));

            services.AddScoped<ICustomerRepository, CustomerRepository>();
            services.AddScoped<IMessageTemplateRepository, MessageTemplateRepository>();
            services.AddScoped<IMessageHistoryRepository, MessageHistoryRepository>();

            services.Configure<MessageBirdOptions>(messageBird =>
            {
                messageBird.AccessKey = configuration["MessageBird:AccessKey"] ?? "";
                var originator = configuration["MessageBird:Originator"];
                if (!string.IsNullOrWhiteSpace(originator))
                    messageBird.Originator = originator;
            });

            services.AddHttpClient<IMessageSender, MessageBirdSmsSender>(client =>
            {
                client.BaseAddress = new Uri("https://rest.messagebird.com/");
                client.Timeout = TimeSpan.FromSeconds(15);
            });

            return services;
        }
    }
}
