namespace InvoiceProject.Application.Feautre.Customer.Query.Handlers;
public class GetAllCustomersQueryHandler(ICustomerService customerService) : IRequestHandler<GetAllCustomersQuery, Result<IEnumerable<CustomerResponse>>>
{
	private readonly ICustomerService _customerService = customerService;
	public async Task<Result<IEnumerable<CustomerResponse>>> Handle(GetAllCustomersQuery request, CancellationToken cancellationToken)
	{
		return await _customerService.GetAllAsync(cancellationToken);
	}

}
