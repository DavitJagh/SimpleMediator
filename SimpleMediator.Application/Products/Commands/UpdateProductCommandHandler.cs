using Mediator;
using SimpleMediator.Domain.Abstraction;
using SimpleMediator.Domain.Models;
using SimpleMediator.Domain;

namespace SimpleMediator.Application.Products.Commands;

public record UpdateProductCommand(int Id, string Name, decimal Price) : CreateProductCommand(Name, Price);

public class UpdateProductCommandHandler(IProductRepository repository) : ICommandHandler<UpdateProductCommand, Result<int>>
{
    private readonly IProductRepository _repository = repository;
    
    public async ValueTask<Result<int>> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
    {
        var product = new Product { Id = request.Id, Name = request.Name, Price = request.Price };
        await _repository.UpdateAsync(product, cancellationToken);
        
        return Result<int>.Success(request.Id);
    }
}
