using Mediator;
using SimpleMediator.Domain.Abstraction;
using SimpleMediator.Domain.Models;
using SimpleMediator.Domain;

namespace SimpleMediator.Application.Products.Commands;

public record CreateProductCommand(string Name, decimal Price) : ICommand<Result<int>>;

public class CreateProductCommandHandler(IProductRepository repository, IOrderRepository orderRepository)
 : ICommandHandler<CreateProductCommand, Result<int>>
{
    private readonly IProductRepository _productRepository = repository;
    private readonly IOrderRepository _orderRepository = orderRepository;
        
    public async ValueTask<Result<int>> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {
        var product = new Product { Name = request.Name, Price = request.Price };
        int newId = await _productRepository.AddAsync(product, cancellationToken);

        // Example 2nd Repository call (Business Logic demonstration)
        var initialOrder = new Order { ProductId = newId.ToString(), Quantity = 1 };
        await _orderRepository.AddAsync(initialOrder, cancellationToken);

        // 4. Single SaveChanges call in the handler for consistency. 
        // NOTE: In real EF Core apps, you would inject IUnitOfWork directly to commit all repository changes at once.
        await _productRepository.SaveChangesAsync(cancellationToken);
        
        return Result<int>.Success(newId);
    }
}

