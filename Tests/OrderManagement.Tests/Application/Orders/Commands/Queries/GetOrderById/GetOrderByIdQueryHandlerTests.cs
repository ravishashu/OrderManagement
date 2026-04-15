using Moq;
using OrderManagement.Application.Abstractions.Persistence;
using OrderManagement.Application.Orders.Commands.Queries.GetOrderById;
using OrderManagement.Domain.Entities;
using OrderManagement.Domain.Enums;
using OrderManagement.Domain.Exceptions;
using OrderManagement.Domain.ValueObjects;

namespace OrderManagement.Tests.Application.Orders.Commands.Queries.GetOrderById;

[TestClass]
public class GetOrderByIdQueryHandlerTests
{
    private Mock<IOrderRepository> _orderRepositoryMock = null!;
    private GetOrderByIdQueryHandler _handler = null!;

    [TestInitialize]
    public void Setup()
    {
        _orderRepositoryMock = new Mock<IOrderRepository>();
        _handler = new GetOrderByIdQueryHandler(_orderRepositoryMock.Object);
    }

    [TestMethod]
    public async Task Handle_Should_Return_OrderDto_When_Order_Exists()
    {
        var order = CreateOrder(
            orderId: "O001",
            customerId: "C123",
            classification: OrderClassification.Medium,
            items: new List<OrderItem>
            {
                    new(new Sku("A1"), 2, new Money(10m)),
                    new(new Sku("B2"), 1, new Money(30m))
            });

        _orderRepositoryMock
            .Setup(x => x.GetByIdAsync("O001", It.IsAny<CancellationToken>()))
            .ReturnsAsync(order);

        var query = new GetOrderByIdQuery("O001");

        var result = await _handler.Handle(query, CancellationToken.None);

        Assert.IsNotNull(result);
        Assert.AreEqual("O001", result.OrderId);
        Assert.AreEqual("C123", result.CustomerId);
        Assert.AreEqual(50m, result.Total);
        Assert.AreEqual(OrderClassification.Medium, result.Classification);
        Assert.AreEqual(2, result.Items.Count);

        Assert.AreEqual("A1", result.Items[0].Sku);
        Assert.AreEqual(2, result.Items[0].Quantity);
        Assert.AreEqual(10m, result.Items[0].Price);
        Assert.AreEqual(20m, result.Items[0].LineTotal);

        Assert.AreEqual("B2", result.Items[1].Sku);
        Assert.AreEqual(1, result.Items[1].Quantity);
        Assert.AreEqual(30m, result.Items[1].Price);
        Assert.AreEqual(30m, result.Items[1].LineTotal);
    }

    [TestMethod]
    public async Task Handle_Should_Throw_OrderNotFoundException_When_Order_Does_Not_Exist()
    {
        _orderRepositoryMock
            .Setup(x => x.GetByIdAsync("O404", It.IsAny<CancellationToken>()))
            .ReturnsAsync((Order?)null);

        var query = new GetOrderByIdQuery("O404");

        await Assert.ThrowsExceptionAsync<OrderNotFoundException>(async () =>
        {
            await _handler.Handle(query, CancellationToken.None);
        });
    }

    [TestMethod]
    public async Task Handle_Should_Call_Repository_With_Correct_OrderId()
    {
        var order = CreateOrder(
            orderId: "O123",
            customerId: "C001",
            classification: OrderClassification.Low,
            items: new List<OrderItem>
            {
                    new(new Sku("A1"), 1, new Money(20m))
            });

        _orderRepositoryMock
            .Setup(x => x.GetByIdAsync("O123", It.IsAny<CancellationToken>()))
            .ReturnsAsync(order);

        var query = new GetOrderByIdQuery("O123");

        await _handler.Handle(query, CancellationToken.None);

        _orderRepositoryMock.Verify(
            x => x.GetByIdAsync("O123", It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [TestMethod]
    public async Task Handle_Should_Propagate_CancellationToken_To_Repository()
    {
        var order = CreateOrder(
            orderId: "O888",
            customerId: "C888",
            classification: OrderClassification.High,
            items: new List<OrderItem>
            {
                    new(new Sku("A1"), 2, new Money(60m))
            });

        var cancellationToken = new CancellationTokenSource().Token;

        _orderRepositoryMock
            .Setup(x => x.GetByIdAsync("O888", cancellationToken))
            .ReturnsAsync(order);

        var query = new GetOrderByIdQuery("O888");

        await _handler.Handle(query, cancellationToken);

        _orderRepositoryMock.Verify(
            x => x.GetByIdAsync("O888", cancellationToken),
            Times.Once);
    }

    private static Order CreateOrder(
        string orderId,
        string customerId,
        OrderClassification classification,
        List<OrderItem> items)
    {
        var order = new Order(
            new OrderId(orderId),
            new CustomerId(customerId),
            items);

        order.Classify(classification);

        return order;
    }
}