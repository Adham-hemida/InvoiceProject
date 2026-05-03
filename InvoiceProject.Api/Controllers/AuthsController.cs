using InvoiceProject.Application.Abstractions;
using InvoiceProject.Application.Contracts.Auth;
using InvoiceProject.Application.Feautre.Authentication.Commands.Models;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using System.Threading.RateLimiting;

namespace InvoiceProject.Api.Controllers;
[Route("api/[controller]")]
[ApiController]
public class AuthsController(IMediator mediator) : ControllerBase
{
	private readonly IMediator _mediator = mediator;

	[HttpPost("login")]
	public async Task<IActionResult> Login([FromBody]LoginRequest request, CancellationToken cancellationToken = default)
	{
		var authResult = await _mediator.Send(new LoginUserCommand(request), cancellationToken);
		return authResult.IsSuccess ? Ok(authResult.Value) : authResult.ToProblem();

	}
	
	[HttpPost("register")]
	public async Task<IActionResult> Register([FromBody]RegisterRequest request, CancellationToken cancellationToken = default)
	{
		var authResult = await _mediator.Send(new RegisterCommand (request), cancellationToken);
		return authResult.IsSuccess ? NoContent() : authResult.ToProblem();

	}
}
