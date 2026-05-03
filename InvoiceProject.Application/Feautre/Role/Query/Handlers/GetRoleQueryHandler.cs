using InvoiceProject.Application.Contracts.Role;
using InvoiceProject.Application.Feautre.Role.Query.Modles;
using InvoiceProject.Application.Interfaces.IServices;

namespace InvoiceProject.Application.Feautre.Role.Query.Handlers;
public class GetRoleQueryHandler(IRoleServices roleService) : IRequestHandler<GetRoleQuery, Result<RoleResponse>>
{
	private readonly IRoleServices _roleService = roleService;
	public async Task<Result<RoleResponse>> Handle(GetRoleQuery request, CancellationToken cancellationToken)
	{
		return await _roleService.GetAsync(request.RoleId);
	}

}