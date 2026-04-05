using InvoiceProject.Application.Contracts.Customer;
using InvoiceProject.Domain.Entites;

namespace InvoiceProject.Application.Interfaces.IRepository;
public interface ICustomerRepository : IGenericRepository<Customer>
{
	Task<bool> CustomerWithTaxNumberIsExistAsync(CustomerRequest request, CancellationToken cancellationToken);
	Task<bool> CustomerWithNationalIdIsExistAsync(CustomerRequest request, CancellationToken cancellationToken);
	Task<bool> TaxNumberIsExistAsync(CustomerRequest request, CancellationToken cancellationToken);
	Task<bool> NationalIdIsExistAsync(CustomerRequest request, CancellationToken cancellationToken);
}
