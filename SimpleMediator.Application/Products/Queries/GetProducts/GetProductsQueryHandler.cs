using Mediator;
using SimpleMediator.Domain;
using SimpleMediator.Domain.Abstraction;
using SimpleMediator.Domain.DTO;

namespace SimpleMediator.Application.Products.Queries.GetProducts;

public class GetProductsQueryHandler(IProductRepository repository) : IQueryHandler<GetProductsQuery, Result<IEnumerable<ProductDto>>>
{
    private readonly IProductRepository _repository = repository;

    public async ValueTask<Result<IEnumerable<ProductDto>>> Handle(GetProductsQuery request, CancellationToken cancellationToken)
    {
        var products = await _repository.GetAllAsync(cancellationToken);
        IEnumerable<ProductDto> resultData = products.Select(p => new ProductDto(p.Id, p.Name, p.Price)).ToList();

        return Result<IEnumerable<ProductDto>>.Success(resultData);
    }
}