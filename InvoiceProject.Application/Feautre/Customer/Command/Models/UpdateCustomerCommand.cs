namespace InvoiceProject.Application.Feautre.Customer.Command.Models;
public record UpdateCustomerCommand(Guid Id, CustomerRequest CustomerRequest) : IRequest<Result>;
