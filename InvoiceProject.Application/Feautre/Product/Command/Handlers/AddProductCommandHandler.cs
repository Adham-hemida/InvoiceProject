using InvoiceProject.Application.Abstractions;
using InvoiceProject.Application.Contracts.Product;
using InvoiceProject.Application.Feautre.Product.Command.Models;
using InvoiceProject.Application.Interfaces.IServices;
using MediatR;

namespace InvoiceProject.Application.Feautre.Product.Command.Handlers;
public class AddProductCommandHandler(IProductServices productServices) : IRequestHandler<AddProductCommand,Result< ProductResponse>>
{
	private readonly IProductServices _productServices = productServices;

	public async Task<Result<ProductResponse>> Handle(AddProductCommand request, CancellationToken cancellationToken)
	{
		return await _productServices.CreateAsync(request, cancellationToken);
	}
}
