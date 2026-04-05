using InvoiceProject.Application.Contracts.Product;
using InvoiceProject.Application.Feautre.Product.Command.Models;
using InvoiceProject.Application.Interfaces.IRepository;
using InvoiceProject.Domain.Entites;
using InvoiceProject.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace InvoiceProject.Infrastructure.Implementation.Repository;
public class ProductRepository : GenericRepository<Product>, IProductRepository
{
	private readonly ApplicationDbContext _context;
	public ProductRepository(ApplicationDbContext context) : base(context)
	{
		_context = context;
	}


	public async Task<bool> ProductIsExistAsync(AddProductCommand product, CancellationToken cancellationToken)
	{
		return await _context.Products
			.AnyAsync(x => x.Name.ToLower() == product.Name.ToLower(), cancellationToken);
	}
	public async Task<bool> CodeIsExistAsync(AddProductCommand product, CancellationToken cancellationToken)
	{
		return await _context.Products
			.AnyAsync(x => x.Code == product.Code, cancellationToken);
	}



}

