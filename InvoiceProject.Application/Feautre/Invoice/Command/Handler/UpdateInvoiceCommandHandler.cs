using InvoiceProject.Application.Feautre.Invoice.Command.Models;

namespace InvoiceProject.Application.Feautre.Invoice.Command.Handler;
public class UpdateInvoiceCommandHandler(IInvoiceService invoiceService):IRequestHandler<UpdateInvoiceCommand,Result>
{
	private readonly IInvoiceService _invoiceService = invoiceService;

	public async Task<Result> Handle(UpdateInvoiceCommand request, CancellationToken cancellationToken)
	{
       return await _invoiceService.UpdateAsync(request.id,request.UpdateInvoiceRequest,cancellationToken);  
	}
}
