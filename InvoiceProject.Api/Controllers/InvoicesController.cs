using InvoiceProject.Application.Abstractions;
using InvoiceProject.Application.Contracts.Invoice;
using InvoiceProject.Application.Contracts.Product;
using InvoiceProject.Application.Feautre.Customer.Query.Models;
using InvoiceProject.Application.Feautre.Invoice.Command.Models;
using InvoiceProject.Application.Feautre.Invoice.Query.Models;
using InvoiceProject.Application.Feautre.Product.Command.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace InvoiceProject.Api.Controllers;
[Route("api/[controller]")]
[ApiController]
public class InvoicesController(IMediator mediator) : ControllerBase
{
	private readonly IMediator _mediator = mediator;

	[HttpGet("{id}")]
	public async Task<IActionResult> GetById([FromRoute] Guid id, CancellationToken cancellationToken)
	{
		var result = await _mediator.Send(new GetInvoiceQuery(id), cancellationToken);

		return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
	}

	[HttpGet("")]
	public async Task<IActionResult> GetAll()
	{
		var results = await _mediator.Send(new GetAllInvoiceQuery());
		return results.IsSuccess ? Ok(results.Value) : results.ToProblem();
	}

	[HttpPost("")]
	public async Task<IActionResult> Create([FromBody] InvoiceRequest request, CancellationToken cancellationToken)
	{
		var result = await _mediator.Send(new AddInvoiceCommand(request), cancellationToken);

		return result.IsSuccess ? CreatedAtAction(nameof(GetById), new { result.Value.Id }, result.Value)
		: result.ToProblem();
	}

	[HttpPut("{id}")]
	public async Task<IActionResult> Update([FromRoute] Guid id, [FromBody] UpdateInvoiceRequest request, CancellationToken cancellationToken)
	{
		var result = await _mediator.Send(new UpdateInvoiceCommand(id, request), cancellationToken);

		return result.IsSuccess ? NoContent() : result.ToProblem();
	}
		[HttpPut("{id}/toggleStatus")]
	public async Task<IActionResult> ChangeStatus([FromRoute] Guid id, [FromBody] ChangeStatusRequest request, CancellationToken cancellationToken)
	{
		var result = await _mediator.Send(new ChangeStatusCommand(id, request), cancellationToken);

		return result.IsSuccess ? NoContent() : result.ToProblem();
	}

}
