using OrderManagement.Domain.Entities;
using OrderManagement.Domain.Enums;
using OrderManagement.Domain.Exceptions;
using OrderManagement.Domain.Services;
using OrderManagement.Domain.ValueObjects;

namespace OrderManagement.Tests.Domain.Services;

[TestClass]
public class OrderClassifierTests
{
    [TestMethod]
    public void Classify_Should_Return_High_When_Total_Greater_Than_100()
    {
        var order = CreateOrderWithTotal(120m);
        var classifier = CreateClassifier();

        var result = classifier.Classify(order);

        Assert.AreEqual(OrderClassification.High, result);
    }

    [TestMethod]
    public void Classify_Should_Return_Medium_When_Total_Is_Exactly_50()
    {
        var order = CreateOrderWithTotal(50m);
        var classifier = CreateClassifier();

        var result = classifier.Classify(order);

        Assert.AreEqual(OrderClassification.Medium, result);
    }

    [TestMethod]
    public void Classify_Should_Return_Medium_When_Total_Is_Between_50_And_100()
    {
        var order = CreateOrderWithTotal(75m);
        var classifier = CreateClassifier();

        var result = classifier.Classify(order);

        Assert.AreEqual(OrderClassification.Medium, result);
    }

    [TestMethod]
    public void Classify_Should_Return_Medium_When_Total_Is_Exactly_100()
    {
        var order = CreateOrderWithTotal(100m);
        var classifier = CreateClassifier();

        var result = classifier.Classify(order);

        Assert.AreEqual(OrderClassification.Medium, result);
    }

    [TestMethod]
    public void Classify_Should_Return_Low_When_Total_Less_Than_50()
    {
        var order = CreateOrderWithTotal(49.99m);
        var classifier = CreateClassifier();

        var result = classifier.Classify(order);

        Assert.AreEqual(OrderClassification.Low, result);
    }

    [TestMethod]
    public void Classify_Should_Throw_When_No_Rules_Are_Registered()
    {
        var order = CreateOrderWithTotal(75m);
        var classifier = new OrderClassifier(new List<IOrderClassificationRule>());

        Assert.ThrowsException<InvalidOrderException>(() =>
        {
            _ = classifier.Classify(order);
        });
    }

    private static OrderClassifier CreateClassifier()
    {
        return new OrderClassifier(new IOrderClassificationRule[]
        {
                new HighOrderClassificationRule(),
                new MediumOrderClassificationRule(),
                new LowOrderClassificationRule()
        });
    }

    private static Order CreateOrderWithTotal(decimal total)
    {
        var items = new List<OrderItem>
            {
                new(new Sku("A1"), 1, new Money(total))
            };

        return new Order(new OrderId("O001"), new CustomerId("C123"), items);
    }
}