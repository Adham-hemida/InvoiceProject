using InvoiceProject.Application.Feautre.Customer.Command.Models;

namespace InvoiceProject.Application.Feautre.Customer.Command.Handlers;
public class DeleteCustomerCommandHandler(ICustomerService customerService) : IRequestHandler<DeleteCustomerCommand, Result>
{
	private readonly ICustomerService _customerService = customerService;

	public async Task<Result> Handle(DeleteCustomerCommand request, CancellationToken cancellationToken)
	{
       return await _customerService.DeleteAsync(request.Id, cancellationToken);
	}
}
