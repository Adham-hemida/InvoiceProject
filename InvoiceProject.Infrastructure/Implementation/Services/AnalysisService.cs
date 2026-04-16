using InvoiceProject.Application.Abstractions;
using InvoiceProject.Application.Contracts.Analysis;
using InvoiceProject.Application.Contracts.Customer;
using InvoiceProject.Application.Contracts.Product;
using InvoiceProject.Application.Interfaces.IServices;
using InvoiceProject.Application.Interfaces.IUnitOfWork;
using Mapster;
using Microsoft.EntityFrameworkCore;

namespace InvoiceProject.Infrastructure.Implementation.Services;
public class AnalysisService(IUnitOfWork unitOfWork) : IAnalysisService
{
	private readonly IUnitOfWork _unitOfWork = unitOfWork;

	public async Task<Result<AnalysisResponse>> ResultAsync(CancellationToken cancellationToken  = default)
	{
		var subTotal = await _unitOfWork.invoices.GetAsQueryable()
			.SumAsync(i => i.SubTotal, cancellationToken);

		var taxTotal = await _unitOfWork.invoices.GetAsQueryable()
			.SumAsync(i => i.TaxAmount, cancellationToken);

		var discountTotal = await _unitOfWork.invoices.GetAsQueryable()
			.SumAsync(i => i.DiscountAmount, cancellationToken);

		var total = await _unitOfWork.invoices.GetAsQueryable()
			.SumAsync(i => i.TotalAmount, cancellationToken);

		var countOfCustomers = await _unitOfWork.customers.GetAsQueryable()
			.CountAsync(cancellationToken);	
		
		var countOfPerspons = await _unitOfWork.customers.GetAsQueryable()
          .Where(x=>x.Type== "فرد").CountAsync(cancellationToken);
		
		var countOfCompanies = await _unitOfWork.customers.GetAsQueryable()
          .Where(x=>x.Type== "شركة").CountAsync(cancellationToken);
		 

		return Result.Success(new AnalysisResponse(subTotal,taxTotal,discountTotal,total,countOfCustomers,countOfPerspons,countOfCompanies));

	}

	public async Task<Result<IEnumerable<CustomerResponse>>> GetBest10CustomerAsync(CancellationToken cancellationToken)
	{
		var customers = await _unitOfWork.customers.GetAsQueryable()
			.AsNoTracking()
            .OrderByDescending(c => c.Invoices.Sum(i => (decimal?)i.TotalAmount) ?? 0)
			.Take(10)
			.ProjectToType<CustomerResponse>()
			.ToListAsync(cancellationToken);

		return Result.Success<IEnumerable<CustomerResponse>>(customers);
	}

	public async Task<Result<IEnumerable<ProductResponse>>> GetBest10ProductsAsync(CancellationToken cancellationToken)
	{
		var products = await _unitOfWork.products.GetAsQueryable()
			.AsNoTracking()
			.OrderByDescending(p => p.InvoiceItems.Sum(ii => (decimal?)ii.Quantity * ii.UnitPrice) ?? 0)
	         .Take(10)
			.ProjectToType<ProductResponse>()
			.ToListAsync(cancellationToken);

		return Result.Success<IEnumerable<ProductResponse>>(products);
	}
}
