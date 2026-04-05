using InvoiceProject.Application.Contracts.Product;
using InvoiceProject.Application.Feautre.Product.Command.Models;
using InvoiceProject.Domain.Entites;

namespace InvoiceProject.Application.Interfaces.IRepository;
public interface IProductRepository : IGenericRepository<Product>
{
	Task<bool> ProductIsExistAsync(AddProductCommand product, CancellationToken cancellationToken);
	Task<bool> CodeIsExistAsync(AddProductCommand product, CancellationToken cancellationToken);
}
