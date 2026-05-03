using InvoiceProject.Application.Contracts.Role;
using InvoiceProject.Application.Feautre.Role.Command.Modles;
using InvoiceProject.Application.Interfaces.IServices;

namespace InvoiceProject.Application.Feautre.Role.Command.Handler;

public class AddRoleCommandHandler(IRoleServices roleService) : IRequestHandler<AddRoleCommand, Result<RoleResponse>>
{
	private readonly IRoleServices _roleService = roleService;

	public async Task<Result<RoleResponse>> Handle(AddRoleCommand request, CancellationToken cancellationToken)
	{
		return await _roleService.AddAsync(request.RoleRequest);
	}
}