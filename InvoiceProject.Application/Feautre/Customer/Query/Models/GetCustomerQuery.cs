namespace InvoiceProject.Application.Feautre.Customer.Query.Models;

public record GetCustomerQuery (Guid Id) : IRequest<Result<CustomerResponse>>;
