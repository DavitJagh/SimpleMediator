using Mediator;
using SimpleMediator.Domain;
using SimpleMediator.Domain.Abstraction;
using SimpleMediator.Domain.Models;

namespace SimpleMediator.Application.Products.Commands.UpdateProduct;

public class UpdateProductCommandHandler(IProductRepository repository) : ICommandHandler<UpdateProductCommand, Result>
{
    private readonly IProductRepository _repository = repository;

    public async ValueTask<Result> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
    {
        var product = new Product { Id = request.Id, Name = request.Name, Price = request.Price };
        await _repository.UpdateAsync(product, cancellationToken);

        return Result.Success();
    }
}