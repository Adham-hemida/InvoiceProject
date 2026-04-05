using Azure.Core;
using InvoiceProject.Application.Contracts.Customer;
using InvoiceProject.Application.Contracts.Invoice;
using InvoiceProject.Application.Interfaces.IRepository;
using InvoiceProject.Domain.Entites;
using InvoiceProject.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Threading;

namespace InvoiceProject.Infrastructure.Implementation.Repository;
public class InvoiceRepository : GenericRepository<Invoice> , IInvoiceRepository
{
	private readonly ApplicationDbContext _context;
	public InvoiceRepository(ApplicationDbContext context) : base(context)
	{
		_context = context;
	}

	public async Task<bool> InvoiceIsExistAsync(Guid id, CancellationToken cancellationToken)
	{
		return await _context.Invoices
				.AnyAsync(x => x.Id == id, cancellationToken);
	}

	public async Task<bool> CheckCountOfProductsAsync(InvoiceRequest request, CancellationToken cancellationToken)
	{
	var productIds = request.Items.Select(x => x.ProductId).ToList();

	var products = await  _context.Products.Where(x => productIds.Contains(x.Id))
		.ToListAsync(cancellationToken);

		if (products.Count != productIds.Count)
			return false;

		return true;
	}

	public	async Task<InvoiceResponse> ResponseOfInvoice(Guid id,CancellationToken cancellationToken)
	{
		var invoiceResponse = await _context.Invoices
			.Include(x=>x.Customer)
			.Include(x => x.Items)
			   .ThenInclude(s => s.Product)
			   .Where(x => x.Id == id)
			.Select(i => new InvoiceResponse(i.Id,
				i.InvoiceNumber,
				i.SubTotal,
				i.TaxAmount,
				i.DiscountAmount,
				i.TotalAmount,
				i.Customer.Name,
				i.Status,
			i.Items.Select(item => new InvoiceItemResponse(item.Id,item.Quantity, item.UnitPrice,
			item.Discount,item.SalesTotal, item.CalculatedDiscount, item.NetTotal, item.TaxAmount, item.Product.Name)).ToList()
			))
			.SingleOrDefaultAsync(cancellationToken);

		return invoiceResponse;
			
			 
			
	}
}
