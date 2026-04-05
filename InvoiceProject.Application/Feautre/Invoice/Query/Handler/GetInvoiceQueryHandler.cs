using InvoiceProject.Application.Contracts.Invoice;
using InvoiceProject.Application.Feautre.Invoice.Query.Models;

namespace InvoiceProject.Application.Feautre.Invoice.Query.Handler;
public class GetInvoiceQueryHandler(IInvoiceService invoiceService) : IRequestHandler<GetInvoiceQuery,Result<InvoiceResponse>>
{
	private readonly IInvoiceService _invoiceService = invoiceService;

	public async Task<Result<InvoiceResponse>> Handle(GetInvoiceQuery request, CancellationToken cancellationToken)
	{
		return await _invoiceService.GetAsync(request.id, cancellationToken);
	}
}
