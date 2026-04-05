using InvoiceProject.Application.Abstractions;
using InvoiceProject.Application.Feautre.Product.Command.Models;
using InvoiceProject.Application.Interfaces.IServices;
using MediatR;

namespace InvoiceProject.Application.Feautre.Product.Command.Handlers;
public class DeleteProductCommandHandler(IProductServices productServices) : IRequestHandler<DeleteProductCommand, Result>
{
	private readonly IProductServices _productServices = productServices;
	public async Task<Result> Handle(DeleteProductCommand request, CancellationToken cancellationToken)
	{
		return  await _productServices.DeleteAsync(request.id, cancellationToken);
	}

}
