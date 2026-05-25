using FluentAssertions;
using SimpleMediator.Domain.Models;
using SimpleMediator.Infrastructure.DataAccess;

namespace SimpleMediator.UnitTests.Infrastructure;

public class ProductRepositoryTests
{
    [Fact]
    public async Task AddAsync_ShouldAddProductAndSetId()
    {
        var repo = new ProductRepository();
        var product = new Product { Name = "Test Product", Price = 9.99m };

        int newId = await repo.AddAsync(product, CancellationToken.None);

        newId.Should().BeGreaterThan(0);
        var retrieved = await repo.GetByIdAsync(newId, CancellationToken.None);
        retrieved.Should().NotBeNull();
        retrieved!.Name.Should().Be("Test Product");
    }

    [Fact]
    public async Task GetAllAsync_ShouldReturnAllProducts()
    {
        var repo = new ProductRepository();
        await repo.AddAsync(new Product { Name = "P1", Price = 1 }, CancellationToken.None);
        await repo.AddAsync(new Product { Name = "P2", Price = 2 }, CancellationToken.None);

        var products = await repo.GetAllAsync(CancellationToken.None);

        products.Count().Should().BeGreaterThanOrEqualTo(2);
    }
}
