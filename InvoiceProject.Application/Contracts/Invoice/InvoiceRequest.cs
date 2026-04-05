namespace InvoiceProject.Application.Contracts.Invoice;
public record InvoiceRequest(
	Guid CustomerId,
	string Status,
	IList<InvoiceItemRequest> Items
);
