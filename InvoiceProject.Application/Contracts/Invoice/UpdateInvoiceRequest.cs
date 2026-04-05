namespace InvoiceProject.Application.Contracts.Invoice;
public record UpdateInvoiceRequest(
	Guid CustomerId,
	string Status,
	IList<UpdateInvoiceItemRequest> Items
	);
