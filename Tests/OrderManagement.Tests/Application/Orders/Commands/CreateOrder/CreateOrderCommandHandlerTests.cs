using Moq;
using OrderManagement.Application.Abstractions.Persistence;
using OrderManagement.Application.Abstractions.Services;
using OrderManagement.Application.Orders.Commands.CreateOrder;
using OrderManagement.Domain.Entities;
using OrderManagement.Domain.Enums;
using OrderManagement.Domain.Exceptions;
using OrderManagement.Domain.Services;

namespace OrderManagement.Tests.Application.Orders.Commands.CreateOrder;

[TestClass]
public class CreateOrderCommandHandlerTests
{
    private Mock<IOrderRepository> _orderRepositoryMock = null!;
    private Mock<IOrderIdGenerator> _orderIdGeneratorMock = null!;
    private OrderClassifier _orderClassifier = null!;
    private CreateOrderCommandHandler _handler = null!;

    [TestInitialize]
    public void Setup()
    {
        _orderRepositoryMock = new Mock<IOrderRepository>();
        _orderIdGeneratorMock = new Mock<IOrderIdGenerator>();

        _orderClassifier = new OrderClassifier(new IOrderClassificationRule[]
        {
            new HighOrderClassificationRule(),
            new MediumOrderClassificationRule(),
            new LowOrderClassificationRule()
        });

        _handler = new CreateOrderCommandHandler(
            _orderRepositoryMock.Object,
            _orderIdGeneratorMock.Object,
            _orderClassifier);
    }

    [TestMethod]
    public async Task Handle_Should_Create_Order_And_Return_Dto_When_Request_Is_Valid()
    {
        var command = new CreateOrderCommand
        {
            CustomerId = "C123",
            Items =
            {
                new CreateOrderItemModel { Sku = "A1", Quantity = 2, Price = 10m },
                new CreateOrderItemModel { Sku = "B2", Quantity = 1, Price = 25m }
            }
        };

        _orderIdGeneratorMock
            .Setup(x => x.Generate())
            .Returns("O001");

        _orderRepositoryMock
            .Setup(x => x.AddAsync(It.IsAny<Order>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var result = await _handler.Handle(command, CancellationToken.None);

        Assert.IsNotNull(result);
        Assert.AreEqual("O001", result.OrderId);
        Assert.AreEqual("C123", result.CustomerId);
        Assert.AreEqual(45m, result.Total);
        Assert.AreEqual(OrderClassification.Low, result.Classification);
        Assert.AreEqual(2, result.Items.Count);

        Assert.AreEqual("A1", result.Items[0].Sku);
        Assert.AreEqual(2, result.Items[0].Quantity);
        Assert.AreEqual(10m, result.Items[0].Price);
        Assert.AreEqual(20m, result.Items[0].LineTotal);

        Assert.AreEqual("B2", result.Items[1].Sku);
        Assert.AreEqual(1, result.Items[1].Quantity);
        Assert.AreEqual(25m, result.Items[1].Price);
        Assert.AreEqual(25m, result.Items[1].LineTotal);

        _orderIdGeneratorMock.Verify(x => x.Generate(), Times.Once);

        _orderRepositoryMock.Verify(
            x => x.AddAsync(It.IsAny<Order>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [TestMethod]
    public async Task Handle_Should_Classify_Order_As_Medium_When_Total_Is_50()
    {
        var command = new CreateOrderCommand
        {
            CustomerId = "C123",
            Items =
            {
                new CreateOrderItemModel { Sku = "A1", Quantity = 2, Price = 25m }
            }
        };

        _orderIdGeneratorMock
            .Setup(x => x.Generate())
            .Returns("O002");

        _orderRepositoryMock
            .Setup(x => x.AddAsync(It.IsAny<Order>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var result = await _handler.Handle(command, CancellationToken.None);

        Assert.AreEqual("O002", result.OrderId);
        Assert.AreEqual(50m, result.Total);
        Assert.AreEqual(OrderClassification.Medium, result.Classification);
    }

    [TestMethod]
    public async Task Handle_Should_Classify_Order_As_High_When_Total_Is_Greater_Than_100()
    {
        var command = new CreateOrderCommand
        {
            CustomerId = "C123",
            Items =
            {
                new CreateOrderItemModel { Sku = "A1", Quantity = 2, Price = 60m }
            }
        };

        _orderIdGeneratorMock
            .Setup(x => x.Generate())
            .Returns("O003");

        _orderRepositoryMock
            .Setup(x => x.AddAsync(It.IsAny<Order>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var result = await _handler.Handle(command, CancellationToken.None);

        Assert.AreEqual(120m, result.Total);
        Assert.AreEqual(OrderClassification.High, result.Classification);
    }

    [TestMethod]
    public async Task Handle_Should_Save_Order_With_Generated_Id()
    {
        var command = new CreateOrderCommand
        {
            CustomerId = "C777",
            Items =
            {
                new CreateOrderItemModel { Sku = "SKU1", Quantity = 1, Price = 15m }
            }
        };

        _orderIdGeneratorMock
            .Setup(x => x.Generate())
            .Returns("O777");

        Order? savedOrder = null;

        _orderRepositoryMock
            .Setup(x => x.AddAsync(It.IsAny<Order>(), It.IsAny<CancellationToken>()))
            .Callback<Order, CancellationToken>((order, _) => savedOrder = order)
            .Returns(Task.CompletedTask);

        await _handler.Handle(command, CancellationToken.None);

        Assert.IsNotNull(savedOrder);
        Assert.AreEqual("O777", savedOrder!.Id.Value);
        Assert.AreEqual("C777", savedOrder.CustomerId.Value);
        Assert.AreEqual(15m, savedOrder.Total.Amount);
        Assert.AreEqual(OrderClassification.Low, savedOrder.Classification);
    }

    [TestMethod]
    public async Task Handle_Should_Propagate_CancellationToken_To_Repository()
    {
        var command = new CreateOrderCommand
        {
            CustomerId = "C123",
            Items =
            {
                new CreateOrderItemModel { Sku = "A1", Quantity = 1, Price = 10m }
            }
        };

        _orderIdGeneratorMock
            .Setup(x => x.Generate())
            .Returns("O010");

        var cancellationToken = new CancellationTokenSource().Token;

        _orderRepositoryMock
            .Setup(x => x.AddAsync(It.IsAny<Order>(), cancellationToken))
            .Returns(Task.CompletedTask);

        await _handler.Handle(command, cancellationToken);

        _orderRepositoryMock.Verify(
            x => x.AddAsync(It.IsAny<Order>(), cancellationToken),
            Times.Once);
    }

    [TestMethod]
    public async Task Handle_Should_Throw_When_CustomerId_Is_Empty()
    {
        var command = new CreateOrderCommand
        {
            CustomerId = "",
            Items =
            {
                new CreateOrderItemModel { Sku = "A1", Quantity = 1, Price = 10m }
            }
        };

        _orderIdGeneratorMock
            .Setup(x => x.Generate())
            .Returns("O001");

        await Assert.ThrowsExceptionAsync<InvalidOrderException>(async () =>
        {
            await _handler.Handle(command, CancellationToken.None);
        });
    }
}