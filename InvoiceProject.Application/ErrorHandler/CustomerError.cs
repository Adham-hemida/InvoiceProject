using InvoiceProject.Application.Abstractions;
using Microsoft.AspNetCore.Http;

namespace InvoiceProject.Application.ErrorHandler;
public static class CustomerError
{
	public static readonly Error CustomerDuplicated =
		new("Customer.Duplicated", " Customer  is already exist", statusCode: StatusCodes.Status409Conflict);

	public static readonly Error TaxNumberDuplicated =
		new("TaxNumber.Duplicated", " TaxNumber  is already exist", statusCode: StatusCodes.Status409Conflict);

	public static readonly Error NationalIdDuplicated =
		new("NationalId.Duplicated", " NationalId  is already exist", statusCode: StatusCodes.Status409Conflict);

	public static readonly Error CustomerNotFound =
new("Customer.not_found", "No Customer was found with the given Id", StatusCodes.Status404NotFound);


}
