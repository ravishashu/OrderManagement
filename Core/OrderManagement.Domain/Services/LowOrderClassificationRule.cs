using OrderManagement.Domain.Entities;
using OrderManagement.Domain.Enums;

namespace OrderManagement.Domain.Services;

public sealed class LowOrderClassificationRule : IOrderClassificationRule
{
    public bool IsMatch(Order order) => order.Total.Amount < 50;
    public OrderClassification Classification => OrderClassification.Low;
}