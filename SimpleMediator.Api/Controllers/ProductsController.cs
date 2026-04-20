using Mediator;
using Microsoft.AspNetCore.Mvc;
using SimpleMediator.Application.Products;
using SimpleMediator.Application.Products.Commands.CreateProduct;
using SimpleMediator.Application.Products.Commands.DeleteProduct;
using SimpleMediator.Application.Products.Commands.UpdateProduct;
using SimpleMediator.Application.Products.Queries.GetProductById;
using SimpleMediator.Application.Products.Queries.GetProducts;

namespace SimpleMediator.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController(IMediator mediator) : ControllerBase
{
    private readonly IMediator _mediator = mediator;

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetProductsQuery(), cancellationToken);
        IActionResult response = Ok(result.Data);

        return response;
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
    {
        IActionResult response;
        var result = await _mediator.Send(new GetProductByIdQuery(id), cancellationToken);

        if (!result.IsSuccess)
        {
            response = NotFound(result.ErrorMessage);
        }
        else
        {
            response = Ok(result.Data);
        }

        return response;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateProductCommand command, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);
        IActionResult response;

        if (result.IsSuccess)
        {
            response = CreatedAtAction(nameof(GetById), new { id = result.Data }, result.Data);
        }
        else
        {
            response = BadRequest(result.ErrorMessage);
        }

        return response;
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateProductCommand command, CancellationToken cancellationToken)
    {
        IActionResult response;
        if (id != command.Id)
        {
            response = BadRequest("Id mismatch");
        }
        else
        {
            var result = await _mediator.Send(command, cancellationToken);
            if (result.IsSuccess)
            {
                response = NoContent();
            }
            else
            {
                response = BadRequest(result.ErrorMessage);
            }
        }

        return response;
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new DeleteProductCommand(id), cancellationToken);
        IActionResult response = NoContent();

        if (!result.IsSuccess)
        {
            response = BadRequest(result.ErrorMessage);
        }

        return response;
    }
}
