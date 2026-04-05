using InvoiceProject.Application.Contracts.Invoice;
using InvoiceProject.Domain.Entites;

namespace InvoiceProject.Application.Interfaces.IRepository;
public interface IInvoiceRepository : IGenericRepository<Invoice>
{
	Task<bool> InvoiceIsExistAsync(Guid id, CancellationToken cancellationToken);
	Task<bool> CheckCountOfProductsAsync(InvoiceRequest request, CancellationToken cancellationToken);
	Task<InvoiceResponse> ResponseOfInvoice(Guid id, CancellationToken cancellationToken);

}
