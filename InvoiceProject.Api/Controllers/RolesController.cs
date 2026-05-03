using InvoiceProject.Application.Abstractions;
using InvoiceProject.Application.Contracts.Role;
using InvoiceProject.Application.Feautre.Role.Command.Modles;
using InvoiceProject.Application.Feautre.Role.Query.Modles;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace InvoiceProject.Api.Controllers;
[Route("api/[controller]")]
[ApiController]
public class RolesController(IMediator mediator) : ControllerBase
{
	private readonly IMediator _mediator = mediator;

	[HttpGet("")]
	public async Task<IActionResult> GetAll([FromQuery] bool includeDisabled, CancellationToken cancellationToken)
	{
		var roles = await _mediator.Send(new GetAllRolesQuery(includeDisabled), cancellationToken);
		return Ok(roles);
	}

	[HttpGet("{id}")]
	public async Task<IActionResult> Get([FromRoute] string id)
	{
		var result = await _mediator.Send(new GetRoleQuery(id));
		return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
	}

	[HttpPost("")]
	public async Task<IActionResult> Add([FromBody] RoleRequest request)
	{
		var result = await _mediator.Send(new AddRoleCommand(request));
		return result.IsSuccess ? CreatedAtAction(nameof(Get), new { result.Value.Id }, result.Value) : result.ToProblem();
	}

	[HttpPut("{id}")]
	public async Task<IActionResult> Update([FromRoute] string id, [FromBody] RoleRequest request)
	{
		var result = await _mediator.Send(new UpdateRoleCommand(id, request));
		return result.IsSuccess ? NoContent() : result.ToProblem();
	}

	[HttpPut("{id}/toggle-status")]
	public async Task<IActionResult> ToggleStatus([FromRoute] string id)
	{
		var result = await _mediator.Send(new RoleToggleSatausCommand(id));
		return result.IsSuccess ? NoContent() : result.ToProblem();
	}
}
