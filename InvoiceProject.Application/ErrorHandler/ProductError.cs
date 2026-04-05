using InvoiceProject.Application.Abstractions;
using Microsoft.AspNetCore.Http;

namespace InvoiceProject.Application.ErrorHandler;
public static class ProductError
{
	public static readonly Error DuplicatedProduct=
		new("Product.Duplicated", " Another Product is already exist", statusCode: StatusCodes.Status409Conflict);

	public static readonly Error ProductNotFound =
	new("Product.not_found", "No Product was found with the given Id", StatusCodes.Status404NotFound);

	public static readonly Error DuplicatedCode=
		new("Code.Duplicated", " Another Code is already exist", statusCode: StatusCodes.Status409Conflict);
}

