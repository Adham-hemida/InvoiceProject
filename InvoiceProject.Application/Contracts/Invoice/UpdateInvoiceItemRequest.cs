namespace InvoiceProject.Application.Contracts.Invoice;
public record UpdateInvoiceItemRequest(
	Guid?Id,
	int Quantity,
	decimal Discount,
	decimal UnitPrice,
	decimal TaxPercentage,
	Guid ProductId
	);
