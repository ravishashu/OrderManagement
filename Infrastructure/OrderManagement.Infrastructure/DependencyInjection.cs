using Microsoft.Extensions.DependencyInjection;
using OrderManagement.Application.Abstractions.Persistence;
using OrderManagement.Application.Abstractions.Services;
using OrderManagement.Infrastructure.Persistence;
using OrderManagement.Infrastructure.Services;

namespace OrderManagement.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddSingleton<InMemoryDbContext>();
        services.AddSingleton<IOrderRepository, InMemoryOrderRepository>();
        services.AddSingleton<IOrderIdGenerator, SequentialOrderIdGenerator>();

        return services;
    }
}