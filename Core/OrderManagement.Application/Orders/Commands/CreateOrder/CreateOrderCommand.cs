using MediatR;
using OrderManagement.Application.DTOs;

namespace OrderManagement.Application.Orders.Commands.CreateOrder;

public sealed class CreateOrderCommand : IRequest<OrderDto>
{
    public string CustomerId { get; init; } = string.Empty;
    public List<CreateOrderItemModel> Items { get; init; } = new();
}

public sealed class CreateOrderItemModel
{
    public string Sku { get; init; } = string.Empty;
    public int Quantity { get; init; }
    public decimal Price { get; init; }
}