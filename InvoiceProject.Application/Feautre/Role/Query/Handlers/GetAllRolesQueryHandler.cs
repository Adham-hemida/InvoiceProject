using InvoiceProject.Application.Contracts.Role;
using InvoiceProject.Application.Feautre.Role.Query.Modles;

namespace InvoiceProject.Application.Feautre.Role.Query.Handlers;
public class GetAllRolesQueryHandler(IRoleServices roleService) : IRequestHandler<GetAllRolesQuery, IEnumerable<RoleResponse>>
{
	private readonly IRoleServices _roleService = roleService;
	public async Task<IEnumerable<RoleResponse>> Handle(GetAllRolesQuery request, CancellationToken cancellationToken)
	{
		return await _roleService.GetAllAsync(request.IncludeDisabled, cancellationToken);
	}

}
