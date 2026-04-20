using Mediator;
using SimpleMediator.Domain;
using SimpleMediator.Domain.Abstraction;
using SimpleMediator.Domain.DTO;

namespace SimpleMediator.Application.Products.Queries.GetProductById;

public class GetProductByIdQueryHandler(IProductRepository repository) : IQueryHandler<GetProductByIdQuery, Result<ProductDto>>
{
    private readonly IProductRepository _repository = repository;

    public async ValueTask<Result<ProductDto>> Handle(GetProductByIdQuery request, CancellationToken cancellationToken)
    {
        Result<ProductDto> result;
        var product = await _repository.GetByIdAsync(request.Id, cancellationToken);

        if (product != null)
        {
            var dto = new ProductDto(product.Id, product.Name, product.Price);
            result = Result<ProductDto>.Success(dto);
        }
        else
        {
            result = Result<ProductDto>.Failure("Product not found.");
        }

        return result;
    }
}