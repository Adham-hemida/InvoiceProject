using InvoiceProject.Application.Abstractions;

using InvoiceProject.Application.Contracts.Product;
using InvoiceProject.Application.ErrorHandler;
using InvoiceProject.Application.Feautre.Product.Command.Models;
using InvoiceProject.Application.Interfaces.IServices;
using InvoiceProject.Application.Interfaces.IUnitOfWork;
using InvoiceProject.Domain.Entites;
using Mapster;
using Microsoft.EntityFrameworkCore;

namespace InvoiceProject.Infrastructure.Implementation.Services;
public class ProductServices(IUnitOfWork unitOfWork) : IProductServices
{
	private readonly IUnitOfWork _unitOfWork = unitOfWork;

	public async Task<Result<ProductResponse>> GetAsync(Guid id, CancellationToken cancellationToken)
	{
		var product = await _unitOfWork.products.GetByIdAsync(id, cancellationToken);

		if (product is null)
			return Result.Failure<ProductResponse>(ProductError.ProductNotFound);

		return Result.Success(product.Adapt<ProductResponse>());

	}




	public async Task<Result<IEnumerable<ProductResponse>>> GetAllAsync(CancellationToken cancellationToken)
	{
		var products=await _unitOfWork.products.GetAsQueryable()
			.AsNoTracking()
			.ProjectToType<ProductResponse>()
			.ToListAsync(cancellationToken);

		return Result.Success<IEnumerable<ProductResponse>>(products);
	}




	public async Task<Result<ProductResponse>> CreateAsync(AddProductCommand request, CancellationToken cancellationToken)
	{
		var productIsExist= await _unitOfWork.products.ProductIsExistAsync(request, cancellationToken);

		if (productIsExist)
			return Result.Failure<ProductResponse>(ProductError.DuplicatedProduct);

		var codeIsExist=await _unitOfWork.products.CodeIsExistAsync(request, cancellationToken);

		if(codeIsExist)
			return Result.Failure<ProductResponse>(ProductError.DuplicatedCode);

		var product = request.Adapt<Product>();

		await _unitOfWork.products.AddAsync(product,cancellationToken);
		await _unitOfWork.CompleteAsync(cancellationToken);

		return Result.Success(product.Adapt<ProductResponse>());
	}

	public async Task<Result> UpdateAsync(Guid id, ProductRequest request,CancellationToken cancellationToken)
	{
		var productIsExist = await _unitOfWork.products.GetAsQueryable()
			.AnyAsync(x => (x.Name.ToLower() == request.Name.ToLower() || x.Code == request.Code) && x.Id != id);
		
		  if(productIsExist)
		     return Result.Failure(ProductError.DuplicatedProduct);

		var product = await _unitOfWork.products.GetByIdAsync(id, cancellationToken);

		if (product is null)
			return Result.Failure<ProductResponse>(ProductError.ProductNotFound);

		product = request.Adapt(product);

		 _unitOfWork.products.Update(product);
		await _unitOfWork.CompleteAsync(cancellationToken);

		return Result.Success();
	}

	public async Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken)
	{


		var product = await _unitOfWork.products.GetByIdAsync(id, cancellationToken);

		if (product is null)
			return Result.Failure<ProductResponse>(ProductError.ProductNotFound);


		_unitOfWork.products.Delete(product);
		await _unitOfWork.CompleteAsync(cancellationToken);

		return Result.Success();
	}


	public async Task<Result<List<ProductResponse>>> SearchProductAsync(string name,CancellationToken cancellationToken)
	{
		if (string.IsNullOrWhiteSpace(name))
			return Result.Success(new List<ProductResponse>());

		name=name.Trim();
		var products = await _unitOfWork.products
			.GetAsQueryable()
			.Where(p =>( p.Name.Contains(name)|| p.Code.Contains(name)))
			.OrderBy(p => p.Name)
			.Take(10) 
			.Select(p => new ProductResponse( p.Id,p.Name, p.Code,p.UnitPrice,p.StockQuantity
			))
			.ToListAsync(cancellationToken);

		return Result.Success(products);
	}

	

}
