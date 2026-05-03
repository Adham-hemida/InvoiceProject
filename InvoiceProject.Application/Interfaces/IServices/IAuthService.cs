using InvoiceProject.Application.Contracts.Auth;

namespace InvoiceProject.Application.Interfaces.IServices;
public interface IAuthService
{
	Task<Result<AuthResponse>> GetTokenAsync(LoginRequest loginRequest, CancellationToken cancellationToken = default);
	Task<Result> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken = default);
}
