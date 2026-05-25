using FluentAssertions;
using Moq;
using SimpleMediator.Application.Products.Commands;
using SimpleMediator.Domain.Abstraction;
using SimpleMediator.Domain.Models;

namespace SimpleMediator.UnitTests.Application.Products;

public class CreateProductCommandHandlerTests
{
    private readonly Mock<IProductRepository> _productRepoMock;
    private readonly Mock<IOrderRepository> _orderRepoMock;
    private readonly CreateProductCommandHandler _handler;

    public CreateProductCommandHandlerTests()
    {
        _productRepoMock = new Mock<IProductRepository>();
        _orderRepoMock = new Mock<IOrderRepository>();
        _handler = new CreateProductCommandHandler(_productRepoMock.Object, _orderRepoMock.Object);
    }

    [Fact]
    public async Task Handle_ShouldCreateProductAndOrderAndSave_WhenCalled()
    {
        // Arrange
        var command = new CreateProductCommand("Test Product", 99.9m);
        _productRepoMock.Setup(repo => repo.AddAsync(It.IsAny<Product>(), It.IsAny<CancellationToken>()))
                        .ReturnsAsync(100);
        
        _orderRepoMock.Setup(repo => repo.AddAsync(It.IsAny<Order>(), It.IsAny<CancellationToken>()))
                      .Returns(Task.CompletedTask);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data.Should().Be(100);

        _productRepoMock.Verify(repo => repo.AddAsync(It.Is<Product>(p => p.Name == "Test Product" && p.Price == 99.9m), It.IsAny<CancellationToken>()), Times.Once);
        _orderRepoMock.Verify(repo => repo.AddAsync(It.Is<Order>(o => o.ProductId == "100" && o.Quantity == 1), It.IsAny<CancellationToken>()), Times.Once);
        _productRepoMock.Verify(repo => repo.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
}
