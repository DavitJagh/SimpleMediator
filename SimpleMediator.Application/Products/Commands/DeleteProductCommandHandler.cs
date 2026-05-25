using Mediator;
using SimpleMediator.Domain.Abstraction;
using SimpleMediator.Domain;

namespace SimpleMediator.Application.Products.Commands;

public record DeleteProductCommand(int Id) : ICommand<Result>;

public class DeleteProductCommandHandler(IProductRepository repository) : ICommandHandler<DeleteProductCommand, Result>
{
    private readonly IProductRepository _repository = repository;
    
    public async ValueTask<Result> Handle(DeleteProductCommand request, CancellationToken cancellationToken)
    {
        await _repository.DeleteAsync(request.Id, cancellationToken);
        
        return Result.Success();
    }
}
