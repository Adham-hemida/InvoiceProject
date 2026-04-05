namespace InvoiceProject.Application.Feautre.Customer.Query.Models;
public record GetAllCustomersQuery() : IRequest<Result<IEnumerable<CustomerResponse>>>;
