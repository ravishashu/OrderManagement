using OrderManagement.Domain.Enums;
using OrderManagement.Domain.Exceptions;
using OrderManagement.Domain.ValueObjects;

namespace OrderManagement.Domain.Entities;

    public class Order
    {
        private readonly List<OrderItem> _items = new();

        public OrderId Id { get; }
        public CustomerId CustomerId { get; }
        public IReadOnlyCollection<OrderItem> Items => _items.AsReadOnly();
        public Money Total => new(_items.Sum(x => x.LineTotal.Amount));
        public OrderClassification Classification { get; private set; }

        public Order(OrderId id, CustomerId customerId, IEnumerable<OrderItem> items)
        {
            Id = id ?? throw new InvalidOrderException("Order id is required.");
            CustomerId = customerId ?? throw new InvalidOrderException("Customer id is required.");

            if (items == null || !items.Any())
                throw new InvalidOrderException("An order must contain at least one item.");

            _items.AddRange(items);

            Classification = OrderClassification.Unclassified;
        }

        public void Classify(OrderClassification classification)
        {
            Classification = classification;
        }
    }
