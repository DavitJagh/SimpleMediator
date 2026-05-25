using SimpleMediator.Domain;
using SimpleMediator.Domain.Abstraction;
using SimpleMediator.Domain.Models;
using Mediator;

namespace SimpleMediator.Application.Orders.Queries;

public record GetOrderByIdQuery(int Id) : IQuery<Result<Order>>;

public class GetOrderByIdQueryHandler(IOrderRepository repository) : IQueryHandler<GetOrderByIdQuery, Result<Order>>
{
    private readonly IOrderRepository _repository = repository;

    public async ValueTask<Result<Order>> Handle(GetOrderByIdQuery request, CancellationToken cancellationToken)
    {
        var order = await _repository.GetByIdAsync(request.Id, cancellationToken);
        
        if (order == null)
            return Result<Order>.Failure("Order not found.");
            
        return Result<Order>.Success(order);
    }
}
