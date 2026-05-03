using InvoiceProject.Application.Contracts.Role;

namespace InvoiceProject.Application.Interfaces.IServices;
public interface IRoleServices
{
	Task<IEnumerable<RoleResponse>> GetAllAsync(bool includeDisabled = false, CancellationToken cancellationToken = default);
	Task<Result<RoleResponse>> GetAsync(string id);
	Task<Result<RoleResponse>> AddAsync(RoleRequest request);
	Task<Result> UpdateAsync(string id, RoleRequest request);
	Task<Result> ToggleSatausAsync(string id);
}
