using InvoiceProject.Application.Contracts.Role;

namespace InvoiceProject.Application.Feautre.Role.Command.Modles;
public record UpdateRoleCommand(string Id, RoleRequest RoleRequest) : IRequest<Result>;

