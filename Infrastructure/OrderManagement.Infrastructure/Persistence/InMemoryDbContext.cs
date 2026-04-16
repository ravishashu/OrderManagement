using System.Collections.Concurrent;
using OrderManagement.Domain.Entities;

namespace OrderManagement.Infrastructure.Persistence;

public sealed class InMemoryDbContext
{
    public ConcurrentDictionary<string, Order> Orders { get; } = new();
}