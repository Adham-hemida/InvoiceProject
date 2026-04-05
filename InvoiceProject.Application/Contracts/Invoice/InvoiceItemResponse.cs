namespace InvoiceProject.Application.Contracts.Invoice;
public record InvoiceItemResponse(
	Guid Id,
	int Quantity,
	decimal UnitPrice,
	decimal Discount,
	decimal SalesTotal,
	decimal CalculatedDiscount,
	decimal NetTotal,
	decimal TaxAmount,
	string Name
);
