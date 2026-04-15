using MediatR;
using OrderManagement.Application.Abstractions.Persistence;
using OrderManagement.Application.Abstractions.Services;
using OrderManagement.Application.Common.Mappings;
using OrderManagement.Application.DTOs;
using OrderManagement.Domain.Entities;
using OrderManagement.Domain.Services;
using OrderManagement.Domain.ValueObjects;

namespace OrderManagement.Application.Orders.Commands.CreateOrder;

    public sealed class CreateOrderCommandHandler : IRequestHandler<CreateOrderCommand, OrderDto>
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IOrderIdGenerator _orderIdGenerator;
        private readonly OrderClassifier _orderClassifier;

        public CreateOrderCommandHandler(
            IOrderRepository orderRepository,
            IOrderIdGenerator orderIdGenerator,
            OrderClassifier orderClassifier)
        {
            _orderRepository = orderRepository;
            _orderIdGenerator = orderIdGenerator;
            _orderClassifier = orderClassifier;
        }

        public async Task<OrderDto> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
        {
            var orderItems = request.Items.Select(x =>
                    new OrderItem(
                        new Sku(x.Sku),
                        x.Quantity,
                        new Money(x.Price)))
                .ToList();

            var order = new Order(
                new OrderId(_orderIdGenerator.Generate()),
                new CustomerId(request.CustomerId),
                orderItems);

            var classification = _orderClassifier.Classify(order);
            order.Classify(classification);

            await _orderRepository.AddAsync(order, cancellationToken);

            return order.ToDto();
        }
    }
