using OrderManagement.Domain.Exceptions;

namespace OrderManagement.Domain.ValueObjects;

public sealed record CustomerId
{
    public string Value { get; }

    public CustomerId(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new InvalidOrderException("CustomerId cannot be empty.");

        Value = value;
    }

    public override string ToString() => Value;
}