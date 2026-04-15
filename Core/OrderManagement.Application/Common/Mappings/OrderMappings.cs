using OrderManagement.Application.DTOs;
using OrderManagement.Domain.Entities;

namespace OrderManagement.Application.Common.Mappings;

public static class OrderMappings
{
    public static OrderDto ToDto(this Order order)
    {
        return new OrderDto
        {
            OrderId = order.Id.Value,
            CustomerId = order.CustomerId.Value,
            Total = order.Total.Amount,
            Classification = order.Classification,
            Items = order.Items.Select(x => new OrderItemDto
            {
                Sku = x.Sku.Value,
                Quantity = x.Quantity,
                Price = x.Price.Amount,
                LineTotal = x.LineTotal.Amount
            }).ToList()
        };
    }
}