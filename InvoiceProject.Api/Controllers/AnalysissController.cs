using InvoiceProject.Application.Abstractions;
using InvoiceProject.Application.Feautre.Analysis.Query;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace InvoiceProject.Api.Controllers;
[Route("api/[controller]")]
[ApiController]
public class AnalysissController(IMediator mediator) : ControllerBase
{
	private readonly IMediator _mediator = mediator;

	[HttpGet]
	public async Task<IActionResult> ResultAsync()
	{
		var result = await _mediator.Send(new GetAnalysisQuery());
		return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
	}	
	
	[HttpGet("best10Customers")]
	public async Task<IActionResult> GetBest10CustomerAsync()
	{
		var result = await _mediator.Send(new GetBest10CustomerQuery());
		return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
	}
	
	[HttpGet("best10Products")]
	public async Task<IActionResult> GetBest10ProductsAsync()
	{
		var result = await _mediator.Send(new GetBest10ProductsQuery());
		return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
	}
}
