using Microsoft.AspNetCore.Http;

namespace InvoiceProject.Application.ErrorHandler;
public static class InvoiceError
{
	public static readonly Error InvoiceNotFound =
new("Invoice.not_found", "No Invoice was found with the given Id", StatusCodes.Status404NotFound);

	public static readonly Error CountOfProductsIsNotValid =
new("CountProduct.NotValid", "One or more products not found", StatusCodes.Status404NotFound);

	public static readonly Error StockQuantityOfProductNotValid =
new("StockQuantity.NotValid", "Quantity is not available", StatusCodes.Status404NotFound);

}
