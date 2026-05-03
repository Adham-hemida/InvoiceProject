using InvoiceProject.Application.Feautre.Role.Command.Modles;
using InvoiceProject.Application.Interfaces.IServices;

namespace InvoiceProject.Application.Feautre.Role.Command.Handler;
public class RoleToggleSatausCommandHandler(IRoleServices roleService) : IRequestHandler<RoleToggleSatausCommand, Result>
{
	private readonly IRoleServices _roleService = roleService;

	public async Task<Result> Handle(RoleToggleSatausCommand request, CancellationToken cancellationToken)
	{
		return await _roleService.ToggleSatausAsync(request.Id);
	}
}
