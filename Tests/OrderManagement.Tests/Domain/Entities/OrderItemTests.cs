using OrderManagement.Domain.Entities;
using OrderManagement.Domain.Exceptions;
using OrderManagement.Domain.ValueObjects;

namespace OrderManagement.Tests.Domain.Entities;

[TestClass]
public class OrderItemTests
{
    [TestMethod]
    public void Constructor_Should_Create_OrderItem_When_Values_Are_Valid()
    {
        var sku = new Sku("A1");
        var price = new Money(10.50m);

        var item = new OrderItem(sku, 2, price);

        Assert.AreEqual("A1", item.Sku.Value);
        Assert.AreEqual(2, item.Quantity);
        Assert.AreEqual(10.50m, item.Price.Amount);
    }

    [TestMethod]
    public void Constructor_Should_Throw_When_Sku_Is_Null()
    {
        Assert.ThrowsException<InvalidOrderItemException>(() =>
        {
            _ = new OrderItem(null!, 1, new Money(10m));
        });
    }

    [TestMethod]
    public void Constructor_Should_Throw_When_Quantity_Is_Zero()
    {
        Assert.ThrowsException<InvalidOrderItemException>(() =>
        {
            _ = new OrderItem(new Sku("A1"), 0, new Money(10m));
        });
    }

    [TestMethod]
    public void Constructor_Should_Throw_When_Quantity_Is_Negative()
    {
        Assert.ThrowsException<InvalidOrderItemException>(() =>
        {
            _ = new OrderItem(new Sku("A1"), -1, new Money(10m));
        });
    }

    [TestMethod]
    public void Constructor_Should_Throw_When_Price_Is_Null()
    {
        Assert.ThrowsException<InvalidOrderItemException>(() =>
        {
            _ = new OrderItem(new Sku("A1"), 1, null!);
        });
    }

    [TestMethod]
    public void Constructor_Should_Throw_When_Price_Is_Negative()
    {
        Assert.ThrowsException<InvalidOrderItemException>(() =>
        {
            _ = new OrderItem(new Sku("A1"), 1, new Money(-5m));
        });
    }

    [TestMethod]
    public void LineTotal_Should_Return_Quantity_Multiplied_By_Price()
    {
        var item = new OrderItem(new Sku("A1"), 3, new Money(12.25m));

        Assert.AreEqual(36.75m, item.LineTotal.Amount);
    }
}