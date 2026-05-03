using InvoiceProject.Application.Contracts.Role;

namespace InvoiceProject.Application.Feautre.Role.Command.Modles;
public record AddRoleCommand(RoleRequest RoleRequest) : IRequest<Result<RoleResponse>>;

