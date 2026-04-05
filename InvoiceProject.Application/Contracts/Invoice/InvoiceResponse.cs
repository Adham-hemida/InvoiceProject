namespace InvoiceProject.Application.Contracts.Invoice;
public record InvoiceResponse(
	Guid Id,
	string InvoiceNumber,
	decimal SubTotal,
	decimal TaxAmount,
	decimal DiscountAmount,
	decimal TotalAmount,
	string Name,
	string Status,
	IList<InvoiceItemResponse> Items
);
