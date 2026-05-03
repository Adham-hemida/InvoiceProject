using InvoiceProject.Application.Feautre.Role.Command.Modles;

namespace InvoiceProject.Application.Feautre.Role.Command.Handler;
public class UpdateRoleCommandHandler(IRoleServices roleService) : IRequestHandler<UpdateRoleCommand, Result>
{
	private readonly IRoleServices _roleService = roleService;

	public async Task<Result> Handle(UpdateRoleCommand request, CancellationToken cancellationToken)
	{
		return await _roleService.UpdateAsync(request.Id, request.RoleRequest);
	}
}

