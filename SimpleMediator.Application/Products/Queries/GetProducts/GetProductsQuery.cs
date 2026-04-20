using Mediator;
using SimpleMediator.Domain;
using SimpleMediator.Domain.DTO;

namespace SimpleMediator.Application.Products.Queries.GetProducts;

public record GetProductsQuery() : IQuery<Result<IEnumerable<ProductDto>>>;