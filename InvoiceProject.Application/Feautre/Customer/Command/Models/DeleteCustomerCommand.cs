namespace InvoiceProject.Application.Feautre.Customer.Command.Models;
public record DeleteCustomerCommand(Guid Id) : IRequest<Result>;