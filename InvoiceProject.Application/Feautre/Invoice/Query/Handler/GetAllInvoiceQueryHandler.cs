using InvoiceProject.Application.Contracts.Invoice;
using InvoiceProject.Application.Feautre.Invoice.Query.Models;

namespace InvoiceProject.Application.Feautre.Invoice.Query.Handler;
public class GetAllInvoiceQueryHandler(IInvoiceService invoiceService): IRequestHandler<GetAllInvoiceQuery, Result<IEnumerable<InvoiceResponse>>>
{
	private readonly IInvoiceService _invoiceService = invoiceService;

	public async Task<Result<IEnumerable<InvoiceResponse>>> Handle(GetAllInvoiceQuery request, CancellationToken cancellationToken)
	{
		return await _invoiceService.GetAllAsync(cancellationToken);
	}
}
