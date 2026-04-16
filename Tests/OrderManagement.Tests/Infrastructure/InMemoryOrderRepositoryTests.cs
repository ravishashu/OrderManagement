using OrderManagement.Domain.Entities;
using OrderManagement.Domain.ValueObjects;
using OrderManagement.Infrastructure.Persistence;

namespace OrderManagement.Tests.Infrastructure;

[TestClass]
public class InMemoryOrderRepositoryTests
{
    [TestMethod]
    public async Task AddAsync_Should_Save_Order()
    {
        var dbContext = new InMemoryDbContext();
        var repository = new InMemoryOrderRepository(dbContext);

        var order = new Order(
            new OrderId("O001"),
            new CustomerId("C123"),
            new List<OrderItem>
            {
                new(new Sku("A1"), 1, new Money(10m))
            });

        await repository.AddAsync(order);

        Assert.AreEqual(1, dbContext.Orders.Count);
        Assert.IsTrue(dbContext.Orders.ContainsKey("O001"));
    }

    [TestMethod]
    public async Task GetByIdAsync_Should_Return_Order_When_Found()
    {
        var dbContext = new InMemoryDbContext();
        var repository = new InMemoryOrderRepository(dbContext);

        var order = new Order(
            new OrderId("O001"),
            new CustomerId("C123"),
            new List<OrderItem>
            {
                new(new Sku("A1"), 1, new Money(10m))
            });

        dbContext.Orders["O001"] = order;

        var result = await repository.GetByIdAsync("O001");

        Assert.IsNotNull(result);
        Assert.AreEqual("O001", result!.Id.Value);
    }

    [TestMethod]
    public async Task GetByIdAsync_Should_Return_Null_When_Not_Found()
    {
        var dbContext = new InMemoryDbContext();
        var repository = new InMemoryOrderRepository(dbContext);

        var result = await repository.GetByIdAsync("O999");

        Assert.IsNull(result);
    }
}