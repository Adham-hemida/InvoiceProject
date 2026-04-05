using InvoiceProject.Application.Abstractions;
using InvoiceProject.Application.Contracts.Customer;
using InvoiceProject.Application.Contracts.Product;
using InvoiceProject.Application.Feautre.Customer.Command.Models;
using InvoiceProject.Application.Feautre.Customer.Query.Models;
using InvoiceProject.Application.Feautre.Product.Command.Models;
using InvoiceProject.Application.Feautre.Product.Query.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace InvoiceProject.Api.Controllers;
[Route("api/[controller]")]
[ApiController]
public class CustomersController(IMediator mediator) : ControllerBase
{
	private readonly IMediator _mediator = mediator;

	[HttpGet("{id}")]
	public async Task<IActionResult> GetById([FromRoute] Guid id, CancellationToken cancellationToken)
	{
		var result = await _mediator.Send(new GetCustomerQuery(id), cancellationToken);

		return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
	}

	[HttpGet("")]
	public async Task<IActionResult> GetAll()
	{
		var results = await _mediator.Send(new GetAllCustomersQuery());
		return results.IsSuccess ? Ok(results.Value) : results.ToProblem();
	}

	[HttpPost("")]
	public async Task<IActionResult> Create([FromBody] CustomerRequest request, CancellationToken cancellationToken)
	{
		var result = await _mediator.Send(new AddCustomerCommand(request), cancellationToken);

		return result.IsSuccess ? CreatedAtAction(nameof(GetById), new { result.Value.Id }, result.Value)
		: result.ToProblem();
	}

	[HttpPut("{id}")]
	public async Task<IActionResult> Update([FromRoute] Guid id, [FromBody] CustomerRequest request, CancellationToken cancellationToken)
	{
		var result = await _mediator.Send(new UpdateCustomerCommand(id, request), cancellationToken);

		return result.IsSuccess ? NoContent() : result.ToProblem();
	}


	[HttpDelete("{id}")]
	public async Task<IActionResult> Delete([FromRoute] Guid id, CancellationToken cancellationToken)
	{
		var result = await _mediator.Send(new DeleteCustomerCommand(id), cancellationToken);

		return result.IsSuccess ? NoContent() : result.ToProblem();
	}

	[HttpGet("search")]
	public async Task<IActionResult> Search([FromQuery] string nationalId)
	{
		var result = await _mediator.Send(new GetCustomerByNationalIdQuery(nationalId));

		return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
	}
}
