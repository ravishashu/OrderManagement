using OrderManagement.Application.Abstractions.Persistence;
using OrderManagement.Domain.Entities;

namespace OrderManagement.Infrastructure.Persistence;

public sealed class InMemoryOrderRepository : IOrderRepository
{
    private readonly InMemoryDbContext _dbContext;

    public InMemoryOrderRepository(InMemoryDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task AddAsync(Order order, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(order);

        _dbContext.Orders[order.Id.Value] = order;

        return Task.CompletedTask;
    }

    public Task<Order?> GetByIdAsync(string orderId, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(orderId);

        _dbContext.Orders.TryGetValue(orderId, out var order);

        return Task.FromResult(order);
    }
}