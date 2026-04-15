using OrderManagement.Domain.Entities;
using OrderManagement.Domain.Enums;

namespace OrderManagement.Domain.Services;

public sealed class MediumOrderClassificationRule : IOrderClassificationRule
{
    public bool IsMatch(Order order) =>
        order.Total.Amount >= 50 && order.Total.Amount <= 100;

    public OrderClassification Classification => OrderClassification.Medium;
}