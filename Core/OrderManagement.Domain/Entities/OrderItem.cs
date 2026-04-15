using OrderManagement.Domain.Exceptions;
using OrderManagement.Domain.ValueObjects;

namespace OrderManagement.Domain.Entities;

public class OrderItem
{
    public Sku Sku { get; }
    public int Quantity { get; }
    public Money Price { get; }
    public Money LineTotal => new(Quantity * Price.Amount);

    public OrderItem(Sku sku, int quantity, Money price)
    {
        Sku = sku ?? throw new InvalidOrderItemException("SKU is required.");

        if (quantity <= 0)
            throw new InvalidOrderItemException("Quantity must be greater than zero.");

        if (price is null || price.Amount < 0)
            throw new InvalidOrderItemException("Price must be zero or greater.");

        Quantity = quantity;
        Price = price;
    }
}