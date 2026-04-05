using InvoiceProject.Application.Abstractions;
using InvoiceProject.Application.Feautre.Product.Command.Models;
using InvoiceProject.Application.Interfaces.IServices;
using MediatR;

namespace InvoiceProject.Application.Feautre.Product.Command.Handlers;
public class UpdateProductCommandHandler(IProductServices productServices) : IRequestHandler<UpdateProductCommand, Result>
{
	private readonly IProductServices _productServices = productServices;

	public async Task<Result> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
	{
		return await _productServices.UpdateAsync(request.id, request.Request,cancellationToken);
	}
}
