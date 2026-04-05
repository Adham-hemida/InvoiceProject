using InvoiceProject.Application.Abstractions;
using InvoiceProject.Application.Contracts.Customer;

namespace InvoiceProject.Application.Interfaces.IServices;
public interface ICustomerService
{
	Task<Result<CustomerResponse>> GetAsync(Guid id, CancellationToken cancellationToken);
	Task<Result<IEnumerable<CustomerResponse>>> GetAllAsync(CancellationToken cancellationToken);
	Task<Result<CustomerResponse>> CreateAsync(CustomerRequest request, CancellationToken cancellationToken);
	Task<Result> UpdateAsync(Guid id, CustomerRequest request, CancellationToken cancellationToken);
	Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken);
	Task<Result<CustomerResponse>> SearchByNationalIDAsync(string nationalId, CancellationToken cancellationToken);
}
