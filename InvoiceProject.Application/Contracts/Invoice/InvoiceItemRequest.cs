namespace InvoiceProject.Application.Contracts.Invoice;
public record InvoiceItemRequest(
	int Quantity,
    decimal Discount,
    decimal UnitPrice,
	decimal TaxPercentage,
	Guid ProductId
);
