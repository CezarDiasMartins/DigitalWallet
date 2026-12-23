using FluentValidation;
using Mapster;
using Microsoft.Extensions.DependencyInjection;
using Transactions.Application.Interfaces;

namespace Transactions.Application.Services;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        var assembly = typeof(DependencyInjection).Assembly;

        services.AddMediatR(config =>
        {
            config.RegisterServicesFromAssembly(assembly);
            config.AddOpenBehavior(typeof(ValidationBehavior<,>));
        });

        services.AddValidatorsFromAssembly(assembly);

        var mapsterConfig = new TypeAdapterConfig();

        mapsterConfig.Scan(assembly);
        mapsterConfig.Compile();

        services.AddSingleton(mapsterConfig);
        services.AddScoped<IMapper, Mapper>();

        return services;
    }
}