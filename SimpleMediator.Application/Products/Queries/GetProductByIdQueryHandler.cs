using Mediator;
using SimpleMediator.Domain.Abstraction;
using SimpleMediator.Domain.DTO;
using SimpleMediator.Domain;

namespace SimpleMediator.Application.Products.Queries;

public record GetProductByIdQuery(int Id) : IQuery<Result<ProductDto>>;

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
