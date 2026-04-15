using OrderManagement.Domain.Exceptions;

namespace OrderManagement.Domain.ValueObjects;

public sealed record Sku
{
    public string Value { get; }

    public Sku(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new InvalidOrderItemException("SKU cannot be empty.");

        Value = value;
    }

    public override string ToString() => Value;
}