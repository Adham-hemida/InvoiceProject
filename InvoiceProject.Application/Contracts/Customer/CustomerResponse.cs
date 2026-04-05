namespace InvoiceProject.Application.Contracts.Customer;
public record CustomerResponse(Guid Id,
	string Name,
	string Type,
	string? Phone,
	string? City,
	string? Governate,
	string? Street,
	string? TaxNumber,
	string? NationalId
);
