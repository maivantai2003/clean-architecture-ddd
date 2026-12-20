using MassTransit;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using User.Infrastructure.Messaging.Consumers;
namespace User.Infrastructure.Messaging.Configuration
{
    public static class MessagingExtensions
    {
        public static IServiceCollection AddMessagingConfig(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddMassTransit(x =>
            {
                x.AddConsumers(typeof(UserCreatedConsumer).Assembly);
                x.UsingRabbitMq((ctx, cfg) =>
                {
                    var host = configuration["RabbitMQ:HostName"] ?? "localhost";
                    var port = Convert.ToUInt16(configuration["RabbitMQ:Port"] ?? "5672");
                    var virtualHost = configuration["RabbitMQ:VirtualHost"] ?? "/";

                    cfg.Host(host, port, virtualHost, h =>
                    {
                        h.Username(configuration["RabbitMQ:Username"] ?? "guest");
                        h.Password(configuration["RabbitMQ:Password"] ?? "guest");
                    });

                    cfg.ConfigureEndpoints(ctx);
                  
                });
            });

            return services;
        }
    }
}
