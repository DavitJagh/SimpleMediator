using Mediator;
using SimpleMediator.Domain;

namespace SimpleMediator.Application.Products.Commands.CreateProduct;

public record CreateProductCommand(string Name, decimal Price) : ICommand<Result<int>>;