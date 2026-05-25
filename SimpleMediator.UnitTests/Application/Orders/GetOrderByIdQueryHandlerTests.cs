using FluentAssertions;
using Moq;
using SimpleMediator.Application.Orders.Queries;
using SimpleMediator.Domain.Abstraction;
using SimpleMediator.Domain.Models;

namespace SimpleMediator.UnitTests.Application.Orders;

public class GetOrderByIdQueryHandlerTests
{
    private readonly Mock<IOrderRepository> _repositoryMock;
    private readonly GetOrderByIdQueryHandler _handler;

    public GetOrderByIdQueryHandlerTests()
    {
        _repositoryMock = new Mock<IOrderRepository>();
        _handler = new GetOrderByIdQueryHandler(_repositoryMock.Object);
    }

    [Fact]
    public async Task Handle_ShouldReturnOrder_WhenOrderExists()
    {
        // Arrange
        var command = new GetOrderByIdQuery(1);
        var order = new Order { Id = 1, ProductId = "PROD-1", Quantity = 2 };
        _repositoryMock.Setup(x => x.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(order);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data.Should().BeEquivalentTo(order);
    }

    [Fact]
    public async Task Handle_ShouldReturnFailure_WhenOrderDoesNotExist()
    {
        // Arrange
        var command = new GetOrderByIdQuery(99);
        _repositoryMock.Setup(x => x.GetByIdAsync(99, It.IsAny<CancellationToken>())).ReturnsAsync((Order)null!);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorMessage.Should().Be("Order not found.");
    }
}
