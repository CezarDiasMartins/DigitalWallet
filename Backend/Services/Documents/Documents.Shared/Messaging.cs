using MassTransit;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Documents.Shared;

public static class Messaging
{
    public static void AddReceipts(this IServiceCollection services, IConfiguration configuration, Action<IBusRegistrationConfigurator> register)
    {
        services.AddMassTransit(bus =>
        {
            register(bus);
            bus.UsingRabbitMq((context, cfg) =>
            {
                cfg.Host(configuration["RabbitMQ:Host"]!, ushort.Parse(configuration["RabbitMQ:Port"]!), "/", host =>
                {
                    host.Username(configuration["RabbitMQ:Username"]!);
                    host.Password(configuration["RabbitMQ:Password"]!);
                });
                cfg.ConfigureEndpoints(context);
            });
        });
    }
}