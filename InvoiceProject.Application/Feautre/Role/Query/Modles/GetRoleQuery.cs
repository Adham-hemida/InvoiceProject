using InvoiceProject.Application.Contracts.Role;

namespace InvoiceProject.Application.Feautre.Role.Query.Modles;
public record GetRoleQuery(string RoleId) : IRequest<Result<RoleResponse>>;

