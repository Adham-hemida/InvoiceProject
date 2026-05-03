using InvoiceProject.Application.Contracts.Auth;
using InvoiceProject.Application.Feautre.Authentication.Commands.Models;

namespace InvoiceProject.Application.Feautre.Authentication.Commands.Handler;
public class LoginUserCommandHandler(IAuthService authService) : IRequestHandler<LoginUserCommand, Result<AuthResponse>>
{
	private readonly IAuthService _authService = authService;

	public async Task<Result<AuthResponse>> Handle(LoginUserCommand request, CancellationToken cancellationToken)
	{
		return await _authService.GetTokenAsync(request.LoginRequest, cancellationToken);
	}
}