using OrderManagement.Domain.ValueObjects;

namespace OrderManagement.Tests.Domain.ValueObjects;

[TestClass]
public class MoneyTests
{
    [TestMethod]
    public void Constructor_Should_Round_To_Two_Decimal_Places()
    {
        var money = new Money(10.555m);

        Assert.AreEqual(10.56m, money.Amount);
    }

    [TestMethod]
    public void Add_Operator_Should_Add_Two_Money_Values()
    {
        var left = new Money(10.25m);
        var right = new Money(5.10m);

        var result = left + right;

        Assert.AreEqual(15.35m, result.Amount);
    }

    [TestMethod]
    public void Multiply_Operator_Should_Multiply_Quantity_By_Money()
    {
        var money = new Money(12.40m);

        var result = 3 * money;

        Assert.AreEqual(37.20m, result.Amount);
    }
}