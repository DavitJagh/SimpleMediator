using Mediator;
using SimpleMediator.Domain;

namespace SimpleMediator.Application.Products.Commands.DeleteProduct;

public record DeleteProductCommand(int Id) : ICommand<Result>;