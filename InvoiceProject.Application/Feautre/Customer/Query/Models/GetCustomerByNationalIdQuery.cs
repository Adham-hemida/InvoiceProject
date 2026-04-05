namespace InvoiceProject.Application.Feautre.Customer.Query.Models;
public record GetCustomerByNationalIdQuery(string NationalId):IRequest<Result<CustomerResponse>>;
