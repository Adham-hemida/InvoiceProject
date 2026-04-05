using InvoiceProject.Application.Abstractions;
using InvoiceProject.Application.Contracts.Product;
using InvoiceProject.Application.Feautre.Product.Query.Models;
using InvoiceProject.Application.Interfaces.IServices;
using MediatR;

namespace InvoiceProject.Application.Feautre.Product.Query.Handlers;
public class GetProductByIdQueryHandler (IProductServices productServices) : IRequestHandler<GetProductByIdQuery, Result<ProductResponse>>
{
	private readonly IProductServices _productServices = productServices;

	public async Task<Result<ProductResponse>> Handle(GetProductByIdQuery request, CancellationToken cancellationToken)
	{
		return await _productServices.GetAsync(request.id, cancellationToken);
	}
}
