using OrderManagement.Domain.Entities;
using OrderManagement.Domain.Enums;
using OrderManagement.Domain.Exceptions;
using OrderManagement.Domain.ValueObjects;

namespace OrderManagement.Tests.Domain.Entities;

[TestClass]
public class OrderTests
{
    [TestMethod]
    public void Constructor_Should_Create_Order_When_Valid_Data_Is_Provided()
    {
        var items = new List<OrderItem>
        {
            new(new Sku("A1"), 2, new Money(10m)),
            new(new Sku("B2"), 1, new Money(25m))
        };

        var order = new Order(
            new OrderId("O001"),
            new CustomerId("C123"),
            items);

        Assert.AreEqual("O001", order.Id.Value);
        Assert.AreEqual("C123", order.CustomerId.Value);
        Assert.AreEqual(2, order.Items.Count);
        Assert.AreEqual(OrderClassification.Unclassified, order.Classification);
    }

    [TestMethod]
    public void Constructor_Should_Throw_When_OrderId_Is_Null()
    {
        var items = new List<OrderItem>
        {
            new(new Sku("A1"), 1, new Money(10m))
        };

        Assert.ThrowsException<InvalidOrderException>(() =>
        {
            _ = new Order(null!, new CustomerId("C123"), items);
        });
    }

    [TestMethod]
    public void Constructor_Should_Throw_When_CustomerId_Is_Null()
    {
        var items = new List<OrderItem>
        {
            new(new Sku("A1"), 1, new Money(10m))
        };

        Assert.ThrowsException<InvalidOrderException>(() =>
        {
            _ = new Order(new OrderId("O001"), null!, items);
        });
    }

    [TestMethod]
    public void Constructor_Should_Throw_When_Items_Is_Null()
    {
        Assert.ThrowsException<InvalidOrderException>(() =>
        {
            _ = new Order(new OrderId("O001"), new CustomerId("C123"), null!);
        });
    }

    [TestMethod]
    public void Constructor_Should_Throw_When_Items_Is_Empty()
    {
        Assert.ThrowsException<InvalidOrderException>(() =>
        {
            _ = new Order(new OrderId("O001"), new CustomerId("C123"), new List<OrderItem>());
        });
    }

    [TestMethod]
    public void Total_Should_Return_Sum_Of_All_LineTotals()
    {
        var items = new List<OrderItem>
        {
            new(new Sku("A1"), 2, new Money(10m)),   // 20
            new(new Sku("B2"), 1, new Money(25m))    // 25
        };

        var order = new Order(new OrderId("O001"), new CustomerId("C123"), items);

        Assert.AreEqual(45m, order.Total.Amount);
    }

    [TestMethod]
    public void Classify_Should_Set_Classification()
    {
        var items = new List<OrderItem>
        {
            new(new Sku("A1"), 1, new Money(10m))
        };

        var order = new Order(new OrderId("O001"), new CustomerId("C123"), items);

        order.Classify(OrderClassification.Medium);

        Assert.AreEqual(OrderClassification.Medium, order.Classification);
    }
}