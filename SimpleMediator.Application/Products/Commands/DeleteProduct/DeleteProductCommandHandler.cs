using Mediator;
using SimpleMediator.Domain;
using SimpleMediator.Domain.Abstraction;

namespace SimpleMediator.Application.Products.Commands.DeleteProduct;

public class DeleteProductCommandHandler(IProductRepository repository) : ICommandHandler<DeleteProductCommand, Result>
{
    private readonly IProductRepository _repository = repository;

    public async ValueTask<Result> Handle(DeleteProductCommand request, CancellationToken cancellationToken)
    {
        await _repository.DeleteAsync(request.Id, cancellationToken);

        return Result.Success();
    }
}