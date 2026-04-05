using InvoiceProject.Application.Interfaces.IRepository;
using InvoiceProject.Application.Interfaces.IUnitOfWork;
using InvoiceProject.Infrastructure.Data;
using InvoiceProject.Infrastructure.Implementation.Repository;
using Microsoft.EntityFrameworkCore;

namespace InvoiceProject.Infrastructure.Implementation.UnitOfWork;
public class UnitOfWork : IUnitOfWork
{
	private readonly ApplicationDbContext _context;
	public UnitOfWork(ApplicationDbContext context)
	{
		_context=context;
		products=new ProductRepository(_context);
		customers = new CustomRepository(_context);
		invoices = new InvoiceRepository(_context);
		invoiceItems = new InvoiceItemsRepository(_context);

	}
	public IProductRepository products { get; private set; }
	public ICustomerRepository customers { get; private set; }
	public IInvoiceRepository invoices { get; private set; }
	public IInvoiceItemsRepository invoiceItems { get; private set; }

	public async Task<int> CompleteAsync(CancellationToken cancellationToken = default)
	{
		return await _context.SaveChangesAsync(cancellationToken);
	}

	public void Dispose()
	{
		_context.Dispose();
	}
}
