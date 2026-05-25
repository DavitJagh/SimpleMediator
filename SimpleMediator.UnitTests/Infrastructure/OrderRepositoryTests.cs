using FluentAssertions;
using SimpleMediator.Domain.Models;
using SimpleMediator.Infrastructure.DataAccess;

namespace SimpleMediator.UnitTests.Infrastructure;

public class OrderRepositoryTests
{
    [Fact]
    public async Task AddAsync_ShouldAddOrderAndSetId()
    {
        var repo = new OrderRepository();
        var order = new Order { ProductId = "Test", Quantity = 2 };

        await repo.AddAsync(order, CancellationToken.None);

        order.Id.Should().BeGreaterThan(0);
        var retrieved = await repo.GetByIdAsync(order.Id, CancellationToken.None);
        retrieved.Should().NotBeNull();
        retrieved!.ProductId.Should().Be("Test");
    }

    [Fact]
    public async Task GetByIdAsync_ShouldReturnNull_WhenOrderDoesNotExist()
    {
        var repo = new OrderRepository();
        var retrieved = await repo.GetByIdAsync(999, CancellationToken.None);
        retrieved.Should().BeNull();
    }
}
