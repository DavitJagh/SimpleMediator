using FluentAssertions;
using Moq;
using SimpleMediator.Application.Orders.Commands;
using SimpleMediator.Domain.Abstraction;
using SimpleMediator.Domain.Models;

namespace SimpleMediator.UnitTests.Application.Orders;

public class CreateOrderCommandHandlerTests
{
    private readonly Mock<IOrderRepository> _orderRepositoryMock;
    private readonly CreateOrderCommandHandler _handler;

    public CreateOrderCommandHandlerTests()
    {
        _orderRepositoryMock = new Mock<IOrderRepository>();
        _handler = new CreateOrderCommandHandler(_orderRepositoryMock.Object);
    }

    [Fact]
    public async Task Handle_ShouldCreateOrderAndSave_WhenCalled()
    {
        // Arrange
        var command = new CreateOrderCommand("PROD-1", 5);
        _orderRepositoryMock.Setup(repo => repo.AddAsync(It.IsAny<Order>(), It.IsAny<CancellationToken>()))
            .Callback<Order, CancellationToken>((order, ct) => order.Id = 10)
            .Returns(Task.CompletedTask);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data.Should().Be(10);
        
        _orderRepositoryMock.Verify(repo => repo.AddAsync(It.Is<Order>(o => o.ProductId == "PROD-1" && o.Quantity == 5), It.IsAny<CancellationToken>()), Times.Once);
        _orderRepositoryMock.Verify(repo => repo.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
}
