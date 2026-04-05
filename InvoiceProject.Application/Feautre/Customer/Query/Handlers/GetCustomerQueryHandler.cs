namespace InvoiceProject.Application.Feautre.Customer.Query.Handlers;
public class GetCustomerQueryHandler (ICustomerService customerService) : IRequestHandler<GetCustomerQuery, Result<CustomerResponse>>
{
	private readonly ICustomerService _customerService = customerService;
	public async Task<Result<CustomerResponse>> Handle(GetCustomerQuery request, CancellationToken cancellationToken)
	{
		return await _customerService.GetAsync(request.Id, cancellationToken);
	}

}
