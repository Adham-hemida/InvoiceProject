using InvoiceProject.Application.Contracts.Auth;
using InvoiceProject.Application.Feautre.Authentication.Commands.Models;

namespace InvoiceProject.Application.Feautre.Authentication.Commands.Handler;

public class RegisterCommandHandler(IAuthService authService) : IRequestHandler<RegisterCommand, Result>
{
	private readonly IAuthService _authService = authService;

	public async Task<Result> Handle(RegisterCommand request, CancellationToken cancellationToken)
	{
		return await _authService.RegisterAsync(request.RegisterRequest, cancellationToken);
	}
}