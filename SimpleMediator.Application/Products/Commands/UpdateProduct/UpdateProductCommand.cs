using Mediator;
using SimpleMediator.Domain;

namespace SimpleMediator.Application.Products.Commands.UpdateProduct;

public record UpdateProductCommand(int Id, string Name, decimal Price) : ICommand<Result>;