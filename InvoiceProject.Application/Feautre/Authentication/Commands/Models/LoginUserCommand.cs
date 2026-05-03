using InvoiceProject.Application.Contracts.Auth;

namespace InvoiceProject.Application.Feautre.Authentication.Commands.Models;
public record LoginUserCommand(LoginRequest LoginRequest) : IRequest<Result<AuthResponse>>;

