using InvoiceProject.Application.Abstractions;
using InvoiceProject.Application.Contracts.Customer;
using MediatR;

namespace InvoiceProject.Application.Feautre.Customer.Command.Models;
public record AddCustomerCommand(CustomerRequest CustomerRequest) : IRequest<Result<CustomerResponse>>;
