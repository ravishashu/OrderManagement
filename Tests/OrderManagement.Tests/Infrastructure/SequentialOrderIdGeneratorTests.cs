using OrderManagement.Infrastructure.Services;

namespace OrderManagement.Tests.Infrastructure;

[TestClass]
public class SequentialOrderIdGeneratorTests
{
    [TestMethod]
    public void Generate_Should_Return_Sequential_Order_Ids()
    {
        var generator = new SequentialOrderIdGenerator();

        var first = generator.Generate();
        var second = generator.Generate();
        var third = generator.Generate();

        Assert.AreEqual("O001", first);
        Assert.AreEqual("O002", second);
        Assert.AreEqual("O003", third);
    }
}