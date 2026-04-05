using InvoiceProject.Application.Abstractions;
using InvoiceProject.Application.Contracts.Product;
using InvoiceProject.Application.Feautre.Product.Command.Models;

namespace InvoiceProject.Application.Interfaces.IServices;
public interface IProductServices
{
	Task<Result<ProductResponse>> GetAsync(Guid id, CancellationToken cancellationToken);
	Task<Result<IEnumerable<ProductResponse>>> GetAllAsync(CancellationToken cancellationToken);
	 Task<Result<ProductResponse>> CreateAsync(AddProductCommand request,CancellationToken cancellationToken);
	Task<Result> UpdateAsync(Guid id, ProductRequest request, CancellationToken cancellationToken);
	Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken);
	Task<Result<List<ProductResponse>>> SearchProductAsync(string name, CancellationToken cancellationToken);
}
