using InvoiceProject.Application.Feautre.Invoice.Command.Models;

namespace InvoiceProject.Application.Feautre.Invoice.Command.Handler;
public class ChangeStatusCommandHandler(IInvoiceService invoiceService) : IRequestHandler<ChangeStatusCommand, Result>
{
	public async Task<Result> Handle(ChangeStatusCommand request, CancellationToken cancellationToken)
	{
		return await invoiceService.ChangeStatus(request.Id, request.StatusRequest, cancellationToken);
	}
}
