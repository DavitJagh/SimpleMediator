using SimpleMediator.Domain;
using SimpleMediator.Domain.Abstraction;
using SimpleMediator.Domain.Models;
using Mediator;

namespace SimpleMediator.Application.Orders.Commands;

public record CreateOrderCommand(string ProductId, int Quantity) : ICommand<Result<int>>;

public class CreateOrderCommandHandler(IOrderRepository repository) : ICommandHandler<CreateOrderCommand, Result<int>>
{
    private readonly IOrderRepository _repository = repository;

    public async ValueTask<Result<int>> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
    {
        var order = new Order { ProductId = request.ProductId, Quantity = request.Quantity };
        
        await _repository.AddAsync(order, cancellationToken);
        
        await _repository.SaveChangesAsync(cancellationToken); // Single save change
        
        return Result<int>.Success(order.Id);
    }
}
