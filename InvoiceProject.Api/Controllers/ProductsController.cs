using InvoiceProject.Application.Abstractions;
using InvoiceProject.Application.Contracts.Product;
using InvoiceProject.Application.Feautre.Product.Command.Models;
using InvoiceProject.Application.Feautre.Product.Query.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace InvoiceProject.Api.Controllers;
[Route("api/[controller]")]
[ApiController]
public class ProductsController(IMediator mediator) : ControllerBase
{
	private readonly IMediator _mediator = mediator;


	[HttpGet("{id}")]
	public async Task<IActionResult> GetById([FromRoute] Guid id, CancellationToken cancellationToken)
	{
		var result = await _mediator.Send(new GetProductByIdQuery(id), cancellationToken);

		return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
	}

	[HttpGet("")]
	public async Task<IActionResult> GetAll()
	{
		var results = await _mediator.Send(new GetAllProductsQuery());
		return results.IsSuccess ? Ok(results.Value): results.ToProblem();
	}


	[HttpPost("")]
	public async Task<IActionResult> Create([FromBody] AddProductCommand request, CancellationToken cancellationToken)
	{
		var result = await _mediator.Send(request, cancellationToken);

		return result.IsSuccess ?
			CreatedAtAction(nameof(GetById), new { result.Value.Id }, result.Value)
            : result.ToProblem();
	}
	
	[HttpPut("{id}")]
	public async Task<IActionResult> Update([FromRoute]Guid id,[FromBody] ProductRequest request, CancellationToken cancellationToken)
	{
		var result = await _mediator.Send(new UpdateProductCommand(id,request), cancellationToken);

		return result.IsSuccess ? NoContent() : result.ToProblem();
	}
		[HttpDelete("{id}")]
	public async Task<IActionResult> Delete([FromRoute]Guid id, CancellationToken cancellationToken)
	{
		var result = await _mediator.Send(new DeleteProductCommand(id), cancellationToken);

		return result.IsSuccess ? NoContent() : result.ToProblem();
	}

	[HttpGet("search")]
	public async Task<IActionResult> Search([FromQuery] string name)
	{
		var result = await _mediator.Send(new SearchProductQuery(name));

		return result.IsSuccess ? Ok(result.Value): result.ToProblem();
	}


}