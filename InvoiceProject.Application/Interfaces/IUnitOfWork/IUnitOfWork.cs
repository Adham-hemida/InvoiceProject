using InvoiceProject.Application.Interfaces.IRepository;

namespace InvoiceProject.Application.Interfaces.IUnitOfWork;
public interface IUnitOfWork : IDisposable
{
	IProductRepository products  { get; }
	IInvoiceRepository invoices { get; }
    ICustomerRepository customers { get; }
	IInvoiceItemsRepository invoiceItems { get; }
	Task<int> CompleteAsync(CancellationToken cancellationToken = default);
}
