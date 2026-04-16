using OrderManagement.Application.Abstractions.Services;

namespace OrderManagement.Infrastructure.Services;

public sealed class SequentialOrderIdGenerator : IOrderIdGenerator
{
    private int _counter = 0;

    public string Generate()
    {
        var next = Interlocked.Increment(ref _counter);
        return $"O{next:D3}";
    }
}