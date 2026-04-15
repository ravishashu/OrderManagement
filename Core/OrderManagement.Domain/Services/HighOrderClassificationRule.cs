using OrderManagement.Domain.Entities;
using OrderManagement.Domain.Enums;

namespace OrderManagement.Domain.Services
{
    public sealed class HighOrderClassificationRule : IOrderClassificationRule
    {
        public bool IsMatch(Order order) => order.Total.Amount > 100;
        public OrderClassification Classification => OrderClassification.High;
    }
}