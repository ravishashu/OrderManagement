using OrderManagement.Domain.Entities;
using OrderManagement.Domain.Enums;
using OrderManagement.Domain.Services;
using OrderManagement.Domain.ValueObjects;

namespace OrderManagement.Tests.Domain.Services;

[TestClass]
public class ClassificationRuleTests
{
    [DataTestMethod]
    [DataRow("101")]
    [DataRow("250")]
    public void HighOrderClassificationRule_Should_Match_When_Total_Is_Greater_Than_100(string totalText)
    {
        var total = decimal.Parse(totalText);
        var rule = new HighOrderClassificationRule();
        var order = CreateOrder(total);

        Assert.IsTrue(rule.IsMatch(order));
        Assert.AreEqual(OrderClassification.High, rule.Classification);
    }

    [DataTestMethod]
    [DataRow("50")]
    [DataRow("75")]
    [DataRow("100")]
    public void MediumOrderClassificationRule_Should_Match_When_Total_Is_Between_50_And_100(string totalText)
    {
        var total = decimal.Parse(totalText);
        var rule = new MediumOrderClassificationRule();
        var order = CreateOrder(total);

        Assert.IsTrue(rule.IsMatch(order));
        Assert.AreEqual(OrderClassification.Medium, rule.Classification);
    }

    [DataTestMethod]
    [DataRow("0")]
    [DataRow("10")]
    [DataRow("49.99")]
    public void LowOrderClassificationRule_Should_Match_When_Total_Is_Less_Than_50(string totalText)
    {
        var total = decimal.Parse(totalText);
        var rule = new LowOrderClassificationRule();
        var order = CreateOrder(total);

        Assert.IsTrue(rule.IsMatch(order));
        Assert.AreEqual(OrderClassification.Low, rule.Classification);
    }

    [TestMethod]
    public void HighOrderClassificationRule_Should_Not_Match_When_Total_Is_100()
    {
        var rule = new HighOrderClassificationRule();
        var order = CreateOrder(100m);

        Assert.IsFalse(rule.IsMatch(order));
    }

    [TestMethod]
    public void MediumOrderClassificationRule_Should_Not_Match_When_Total_Is_49_99()
    {
        var rule = new MediumOrderClassificationRule();
        var order = CreateOrder(49.99m);

        Assert.IsFalse(rule.IsMatch(order));
    }

    [TestMethod]
    public void LowOrderClassificationRule_Should_Not_Match_When_Total_Is_50()
    {
        var rule = new LowOrderClassificationRule();
        var order = CreateOrder(50m);

        Assert.IsFalse(rule.IsMatch(order));
    }

    private static Order CreateOrder(decimal total)
    {
        var items = new List<OrderItem>
            {
                new(new Sku("A1"), 1, new Money(total))
            };

        return new Order(new OrderId("O001"), new CustomerId("C123"), items);
    }
}