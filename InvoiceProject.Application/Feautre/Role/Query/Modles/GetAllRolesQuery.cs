using InvoiceProject.Application.Contracts.Role;

namespace InvoiceProject.Application.Feautre.Role.Query.Modles;
public record GetAllRolesQuery(bool IncludeDisabled = false) : IRequest<IEnumerable<RoleResponse>>;

