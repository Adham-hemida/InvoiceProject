using InvoiceProject.Application.Abstractions;
using InvoiceProject.Application.Contracts.Product;
using InvoiceProject.Application.Feautre.Product.Query.Models;
using InvoiceProject.Application.Interfaces.IServices;
using MediatR;

namespace InvoiceProject.Application.Feautre.Product.Query.Handlers;
public class GetAllProductsQueryHandler(IProductServices productServices) : IRequestHandler<GetAllProductsQuery,Result<IEnumerable<ProductResponse>>>
{
	private readonly IProductServices _productServices = productServices;

	public async Task<Result<IEnumerable<ProductResponse>>> Handle(GetAllProductsQuery request, CancellationToken cancellationToken)
	{
		return await _productServices.GetAllAsync(cancellationToken);
 
	}
}
