
namespace InvoiceProject.Application.Feautre.Customer.Query.Handlers;
public class GetCustomerByNationalIdQueryHandler(ICustomerService customerService):IRequestHandler<GetCustomerByNationalIdQuery,Result<CustomerResponse>>
{
	private readonly ICustomerService _customerService = customerService;

	public async Task<Result<CustomerResponse>> Handle(GetCustomerByNationalIdQuery request, CancellationToken cancellationToken)
	{
        return await _customerService.SearchByNationalIDAsync(request.NationalId, cancellationToken);
	}
}
