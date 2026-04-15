namespace OrderManagement.Domain.ValueObjects;

public sealed record Money
{
    public decimal Amount { get; }

    public Money(decimal amount)
    {
        Amount = Math.Round(amount, 2, MidpointRounding.AwayFromZero);
    }

    public static Money operator +(Money left, Money right) => new(left.Amount + right.Amount);
    public static Money operator *(int quantity, Money money) => new(quantity * money.Amount);

    public override string ToString() => Amount.ToString("0.00");
}