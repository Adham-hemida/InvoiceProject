using InvoiceProject.Application.Contracts.Customer;
using InvoiceProject.Application.Feautre.Product.Command.Models;
using InvoiceProject.Application.Interfaces.IRepository;
using InvoiceProject.Domain.Entites;
using InvoiceProject.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace InvoiceProject.Infrastructure.Implementation.Repository;
public class CustomRepository : GenericRepository<Customer>, ICustomerRepository
{
	private readonly ApplicationDbContext _context;
	public CustomRepository(ApplicationDbContext context) : base(context)
	{ _context = context; 
	}

	public async Task<bool> CustomerWithNationalIdIsExistAsync(CustomerRequest request, CancellationToken cancellationToken)
	{
		var name=await _context.Customers
			.AnyAsync(x => x.Name.ToLower() == request.Name.ToLower(), cancellationToken);

		var nationalId = await _context.Customers
			.AnyAsync(x => x.NationalId == request.NationalId, cancellationToken);

		if((name && nationalId) || nationalId)
		   return true;

		return false;

	}


		public async Task<bool> CustomerWithTaxNumberIsExistAsync(CustomerRequest request, CancellationToken cancellationToken)
	{
		var name = await _context.Customers
	       .AnyAsync(x => x.Name.ToLower() == request.Name.ToLower(), cancellationToken);

		var taxNumber=await _context.Customers
			.AnyAsync(x => x.TaxNumber== request.TaxNumber, cancellationToken);

		if ((name && taxNumber)|| taxNumber)
			return true;

		return false;
	}

	public async Task<bool> TaxNumberIsExistAsync(CustomerRequest request, CancellationToken cancellationToken)
	{
	return await _context.Customers
			.AnyAsync(x => x.TaxNumber == request.TaxNumber, cancellationToken);
	}

	public async Task<bool> NationalIdIsExistAsync(CustomerRequest request, CancellationToken cancellationToken)
	{
		return await _context.Customers
			.AnyAsync(x => x.NationalId == request.NationalId, cancellationToken);
	}


}
