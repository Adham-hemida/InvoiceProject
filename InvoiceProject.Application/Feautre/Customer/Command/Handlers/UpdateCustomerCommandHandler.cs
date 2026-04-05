using InvoiceProject.Application.Feautre.Customer.Command.Models;

namespace InvoiceProject.Application.Feautre.Customer.Command.Handlers;
public class UpdateCustomerCommandHandler(ICustomerService customerService) : IRequestHandler<UpdateCustomerCommand, Result>
{
	private readonly ICustomerService _customerService = customerService;
	public async Task<Result> Handle(UpdateCustomerCommand request, CancellationToken cancellationToken)
	{
		return await _customerService.UpdateAsync(request.Id, request.CustomerRequest, cancellationToken);
	}
}
