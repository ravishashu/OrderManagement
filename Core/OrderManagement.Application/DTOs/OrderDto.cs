using OrderManagement.Domain.Enums;

namespace OrderManagement.Application.DTOs;

public sealed class OrderDto
{
    public string OrderId { get; set; } = string.Empty;
    public string CustomerId { get; set; } = string.Empty;
    public List<OrderItemDto> Items { get; set; } = new();
    public decimal Total { get; set; }
    public OrderClassification Classification { get; set; }
}