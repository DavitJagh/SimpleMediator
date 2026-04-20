using Mediator;
using SimpleMediator.Domain;
using SimpleMediator.Domain.DTO;

namespace SimpleMediator.Application.Products.Queries.GetProductById;

public record GetProductByIdQuery(int Id) : IQuery<Result<ProductDto>>;