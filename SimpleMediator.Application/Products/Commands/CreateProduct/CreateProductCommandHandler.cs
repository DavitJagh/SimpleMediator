using Mediator;
using SimpleMediator.Domain;
using SimpleMediator.Domain.Abstraction;
using SimpleMediator.Domain.Models;

namespace SimpleMediator.Application.Products.Commands.CreateProduct;

public class CreateProductCommandHandler(IProductRepository repository) : ICommandHandler<CreateProductCommand, Result<int>>
{
    private readonly IProductRepository _repository = repository;

    public async ValueTask<Result<int>> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {
        var validator = new CreateProductValidator();
        var validationResult = await validator.ValidateAsync(request, cancellationToken);

        Result<int> result;

        if (!validationResult.IsValid)
        {
            var errors = string.Join("; ", validationResult.Errors.Select(e => e.ErrorMessage));
            result = Result<int>.Failure(errors);
        }
        else
        {
            var product = new Product { Name = request.Name, Price = request.Price };
            int newId = await _repository.AddAsync(product, cancellationToken);
            result = Result<int>.Success(newId);
        }

        return result;
    }
}