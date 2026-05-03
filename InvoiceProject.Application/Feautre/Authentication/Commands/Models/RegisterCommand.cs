using InvoiceProject.Application.Contracts.Auth;

namespace InvoiceProject.Application.Feautre.Authentication.Commands.Models;

public record RegisterCommand(RegisterRequest RegisterRequest) : IRequest<Result>;
