using InvoiceProject.Application.Abstractions;
using InvoiceProject.Application.Contracts.Customer;
using InvoiceProject.Application.Feautre.Customer.Command.Models;
using InvoiceProject.Application.Interfaces.IServices;
using MediatR;

namespace InvoiceProject.Application.Feautre.Customer.Command.Handlers;
public class AddCustomerCommandHandler(ICustomerService customerService) :IRequestHandler<AddCustomerCommand, Result<CustomerResponse>>
{
	private readonly ICustomerService _customerService = customerService;

	public async Task<Result<CustomerResponse>> Handle(AddCustomerCommand request, CancellationToken cancellationToken)
	{
		return await _customerService.CreateAsync(request.CustomerRequest, cancellationToken);
	}
}
