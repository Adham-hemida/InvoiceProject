using InvoiceProject.Application.Contracts.Invoice;

namespace InvoiceProject.Application.Interfaces.IServices;
public interface IInvoiceService
{
	Task<Result<InvoiceResponse>> GetAsync(Guid id, CancellationToken cancellationToken);
	Task<Result<IEnumerable<InvoiceResponse>>> GetAllAsync(CancellationToken cancellationToken);
	Task<Result<InvoiceResponse>> AddAsync(InvoiceRequest request, CancellationToken cancellationToken);
	Task<Result> UpdateAsync(Guid id, UpdateInvoiceRequest request, CancellationToken cancellationToken);
	Task<Result> ChangeStatus(Guid id, ChangeStatusRequest request, CancellationToken cancellationToken);
}
