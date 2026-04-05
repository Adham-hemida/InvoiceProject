using InvoiceProject.Application.Contracts.Product;
using InvoiceProject.Application.Feautre.Product.Query.Models;

namespace InvoiceProject.Application.Feautre.Product.Query.Handlers;
public class SearchProductQueryHandler(IProductServices productServices):IRequestHandler<SearchProductQuery,Result<List<ProductResponse>>>
{
	private readonly IProductServices _productServices = productServices;

	public async Task<Result<List<ProductResponse>>> Handle(SearchProductQuery request, CancellationToken cancellationToken)
	{
		return await _productServices.SearchProductAsync(request.Name, cancellationToken);
	}
}
