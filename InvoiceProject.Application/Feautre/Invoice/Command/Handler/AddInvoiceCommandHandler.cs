using InvoiceProject.Application.Contracts.Invoice;
using InvoiceProject.Application.Feautre.Invoice.Command.Models;

namespace InvoiceProject.Application.Feautre.Invoice.Command.Handler;
public class AddInvoiceCommandHandler(IInvoiceService invoiceService) : IRequestHandler<AddInvoiceCommand,Result<InvoiceResponse>>
{
	private readonly IInvoiceService _invoiceService = invoiceService;

	public async Task<Result<InvoiceResponse>> Handle(AddInvoiceCommand request, CancellationToken cancellationToken)
	{
		return await _invoiceService.AddAsync(request.InvoiceRequest, cancellationToken);
	}
}
