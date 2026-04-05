using InvoiceProject.Application.Abstractions;
using InvoiceProject.Application.Contracts.Customer;
using InvoiceProject.Application.Contracts.Product;
using InvoiceProject.Application.ErrorHandler;
using InvoiceProject.Application.Interfaces.IServices;
using InvoiceProject.Application.Interfaces.IUnitOfWork;
using InvoiceProject.Domain.Entites;
using Mapster;
using Microsoft.EntityFrameworkCore;

namespace InvoiceProject.Infrastructure.Implementation.Services;
public class CustomerService(IUnitOfWork unitOfWork) : ICustomerService
{
	private readonly IUnitOfWork _unitOfWork = unitOfWork;


	public async Task<Result<CustomerResponse>> GetAsync(Guid id, CancellationToken cancellationToken)
	{
	    var customer = await _unitOfWork.customers.GetByIdAsync(id, cancellationToken);
	     if (customer is null)
			return Result.Failure<CustomerResponse>(CustomerError.CustomerNotFound);

		return Result.Success(customer.Adapt<CustomerResponse>());

	}


	public async Task<Result<IEnumerable<CustomerResponse>>> GetAllAsync(CancellationToken cancellationToken)
	{
		var customers = await _unitOfWork.customers.GetAsQueryable()
			.AsNoTracking()
			.ProjectToType<CustomerResponse>()
			.ToListAsync(cancellationToken);

		return Result.Success<IEnumerable<CustomerResponse>>(customers);
	}


	public async Task<Result<CustomerResponse>> CreateAsync(CustomerRequest request, CancellationToken cancellationToken)
	{

		if(request.NationalId is not null)
		{
			var nationalIdIsExist=await _unitOfWork.customers.NationalIdIsExistAsync(request, cancellationToken);
			if (nationalIdIsExist)
				return Result.Failure<CustomerResponse>(CustomerError.NationalIdDuplicated);

			var customerIsExist = await _unitOfWork.customers.CustomerWithNationalIdIsExistAsync(request, cancellationToken);
			
			if (customerIsExist)
				return Result.Failure<CustomerResponse>(CustomerError.NationalIdDuplicated);
		}

		if(request.TaxNumber is not null) {
			var taxNumberIsExist= await _unitOfWork.customers.TaxNumberIsExistAsync(request, cancellationToken);
			if (taxNumberIsExist)
				return Result.Failure<CustomerResponse>(CustomerError.TaxNumberDuplicated);
		
			var customerIsExist = await _unitOfWork.customers.CustomerWithTaxNumberIsExistAsync(request, cancellationToken);
		
			if (customerIsExist)
				return Result.Failure<CustomerResponse>(CustomerError.TaxNumberDuplicated);
		}

		var customer = request.Adapt<Customer>();

		await _unitOfWork.customers.AddAsync(customer, cancellationToken);
		await _unitOfWork.CompleteAsync(cancellationToken);

		return Result.Success(customer.Adapt<CustomerResponse>());
	}


	public async Task<Result> UpdateAsync(Guid id, CustomerRequest request, CancellationToken cancellationToken)
	{
		if(request.NationalId is not null)
		{
			var nationalIdIsExist = await _unitOfWork.customers.GetAsQueryable()
				.AnyAsync(x =>  x.NationalId == request.NationalId && x.Id != id);

			if (nationalIdIsExist)
				return Result.Failure<CustomerResponse>(CustomerError.NationalIdDuplicated);


			var customerIsExist = await _unitOfWork.customers.GetAsQueryable()
				.AnyAsync(x => (x.Name.ToLower() == request.Name.ToLower() && x.NationalId == request.NationalId) && x.Id != id);

			if (customerIsExist)
			return Result.Failure(CustomerError.CustomerDuplicated);
		}

		if (request.TaxNumber is not null)
		{
			var taxNumberIsExist = await _unitOfWork.customers.GetAsQueryable().AnyAsync(x => x.TaxNumber == request.TaxNumber && x.Id != id);
			
			if (taxNumberIsExist)
				return Result.Failure<CustomerResponse>(CustomerError.TaxNumberDuplicated);
			
			var customerIsExist = await _unitOfWork.customers.GetAsQueryable()
				.AnyAsync(x => (x.Name.ToLower() == request.Name.ToLower() && x.TaxNumber == request.TaxNumber) && x.Id != id);
		
			if (customerIsExist)
				return Result.Failure(CustomerError.CustomerDuplicated);
		}

		var customer = await _unitOfWork.customers.GetByIdAsync(id, cancellationToken);
		if (customer is null)
			return Result.Failure<CustomerResponse>(CustomerError.CustomerNotFound);

		customer = request.Adapt(customer);

		_unitOfWork.customers.Update(customer);
		await _unitOfWork.CompleteAsync(cancellationToken);

		return Result.Success();
	}

	public async Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken) 
	{ var customer = await _unitOfWork.customers.GetByIdAsync(id, cancellationToken);
		
		if (customer is null)
			return Result.Failure<CustomerResponse>(CustomerError.CustomerNotFound);
		
		_unitOfWork.customers.Delete(customer);
		await _unitOfWork.CompleteAsync(cancellationToken);
		
		return Result.Success();
	}

	public async Task<Result<CustomerResponse>> SearchByNationalIDAsync(string nationalId, CancellationToken cancellationToken)
	
	{ var customer = await _unitOfWork.customers.GetAsQueryable()
				.Where(x => x.NationalId == nationalId).SingleOrDefaultAsync(cancellationToken);

			if(customer is null)
				return Result.Failure<CustomerResponse>(CustomerError.CustomerNotFound);

			var response = customer.Adapt<CustomerResponse>();

		return Result.Success(response);
	}

}
