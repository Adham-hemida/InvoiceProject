namespace InvoiceProject.Application.Contracts.Customer;
public record CustomerRequest(
	string Name,
	string Type,
	string? Phone,
	string? City,
	string? Governate,
	string? Street,
	string? TaxNumber,
	string? NationalId
);
