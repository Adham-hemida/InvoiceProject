using InvoiceProject.Application.Abstractions;
using InvoiceProject.Application.Contracts.Invoice;
using InvoiceProject.Application.ErrorHandler;
using InvoiceProject.Application.Interfaces.IServices;
using InvoiceProject.Application.Interfaces.IUnitOfWork;
using InvoiceProject.Domain.Entites;
using Mapster;
using Microsoft.EntityFrameworkCore;

namespace InvoiceProject.Infrastructure.Implementation.Services;
public class InvoiceService(IUnitOfWork unitOfWork) : IInvoiceService
{
	private readonly IUnitOfWork _unitOfWork = unitOfWork;

	public async Task<Result<InvoiceResponse>> GetAsync(Guid id, CancellationToken cancellationToken)
	{
		var invoice = await _unitOfWork.invoices.GetByIdAsync(id);
		if (invoice is null)
			return Result.Failure<InvoiceResponse>(InvoiceError.InvoiceNotFound);

		var invoiceResponse = await _unitOfWork.invoices.ResponseOfInvoice(invoice.Id, cancellationToken);

		return Result.Success<InvoiceResponse>(invoiceResponse);
	}

	public async Task<Result<IEnumerable<InvoiceResponse>>> GetAllAsync(CancellationToken cancellationToken)
	{
		var invoiceResponse = await _unitOfWork.invoices.GetAsQueryable()
			.Include(i=>i.Customer)
			.Include(i => i.Items)
			  .ThenInclude(x => x.Product)
			.AsNoTracking()
			.Select(i => new InvoiceResponse(i.Id,
				i.InvoiceNumber,	i.SubTotal,	i.TaxAmount,i.DiscountAmount,	i.TotalAmount,	i.Customer.Name,
				i.Status,
			i.Items.Select(item => new InvoiceItemResponse(item.Id,item.Quantity, item.UnitPrice,item.Discount, item.SalesTotal, item.CalculatedDiscount, item.NetTotal, item.TaxAmount, item.Product.Name)).ToList())).ToListAsync(cancellationToken);


		return Result.Success<IEnumerable<InvoiceResponse>>(invoiceResponse);
	}


	public async Task<Result<InvoiceResponse>> AddAsync(InvoiceRequest request, CancellationToken cancellationToken)
	{
		var customer = await _unitOfWork.customers.GetByIdAsync(request.CustomerId, cancellationToken);
		if (customer is null)
			return Result.Failure<InvoiceResponse>(CustomerError.CustomerNotFound);

		var countOfProductsIsValid = await _unitOfWork.invoices.CheckCountOfProductsAsync(request, cancellationToken);
		if (!countOfProductsIsValid)
			return Result.Failure<InvoiceResponse>(InvoiceError.CountOfProductsIsNotValid);

		var invoice = new Invoice
		{
			InvoiceNumber = GenerateInvoiceNumber(),
			CustomerId = request.CustomerId,
			Status = request.Status,
			Items = []
		};


		foreach (var item in request.Items)
		{
			var product = await _unitOfWork.products.GetByIdAsync(item.ProductId, cancellationToken);

			if (product.StockQuantity < item.Quantity)
				return Result.Failure<InvoiceResponse>(InvoiceError.StockQuantityOfProductNotValid);

			product.StockQuantity -= item.Quantity;
			_unitOfWork.products.Update(product);

			var invoiceItem = item.Adapt<InvoiceItem>();
			invoice.Items.Add(invoiceItem);
		}

		CalculateTotals(invoice);

		await _unitOfWork.invoices.AddAsync(invoice, cancellationToken);
		await _unitOfWork.CompleteAsync(cancellationToken);

		var invoiceResponse = await _unitOfWork.invoices.ResponseOfInvoice(invoice.Id, cancellationToken);

		return Result.Success(invoiceResponse);
	}


	public async Task<Result> UpdateAsync(Guid id, UpdateInvoiceRequest request, CancellationToken cancellationToken)
	{
		var invoice = await _unitOfWork.invoices.GetAsQueryable().Where(x => x.Id == id)
			.Include(i => i.Items)
			 .ThenInclude(x=>x.Product)
			.SingleOrDefaultAsync(cancellationToken);

		if (invoice is null)
			return Result.Failure(InvoiceError.InvoiceNotFound);
		invoice.Status=request.Status;

		var existItems = invoice.Items.ToList();

		foreach (var item in request.Items)
		{
			// ده لو مش موجود ف هيضيفه
			if (item.Id is null)
			{
				var product = await _unitOfWork.products.GetByIdAsync(item.ProductId, cancellationToken);

				if (product.StockQuantity < item.Quantity)
					return Result.Failure<InvoiceResponse>(InvoiceError.StockQuantityOfProductNotValid);

				product.StockQuantity -= item.Quantity;
				_unitOfWork.products.Update(product);
				var newItem = item.Adapt<InvoiceItem>();
				invoice.Items.Add(newItem);
			}
			else
			{
				
				var product=await _unitOfWork.products.GetByIdAsync(item.ProductId, cancellationToken);
				if (product is null)
					return Result.Failure(ProductError.ProductNotFound);

				// هتأكد من المخزون ال عندي ان هو يكفي الكمية ال هاخدها
				if (product.StockQuantity < item.Quantity)
					return Result.Failure<InvoiceResponse>(InvoiceError.StockQuantityOfProductNotValid);

				var existingItem = invoice.Items
					.FirstOrDefault(x => x.Id == item.Id);

				if(existingItem.Quantity < item.Quantity)
				{
					product.StockQuantity=product.StockQuantity-(item.Quantity-existingItem.Quantity);
				}
				else
					product.StockQuantity=product.StockQuantity+(existingItem.Quantity - item.Quantity);

				item.Adapt(existingItem);
				
			}
		}

		// هحذف ال مش موجود عندي

		var requestIds=request.Items.Where(i=>i.Id.HasValue)
			.Select(x => x.Id).ToList();

		var removeItems= existItems.Where(x=>!requestIds.Contains(x.Id));


		foreach (var item in removeItems)
		{
			invoice.Items.Remove(item);	
		}

		CalculateTotals(invoice);
        await _unitOfWork.CompleteAsync(cancellationToken);
		return Result.Success();

	}

	public async Task<Result> ChangeStatus(Guid id,ChangeStatusRequest request, CancellationToken cancellationToken)
	{
		var invoice = await _unitOfWork.invoices.GetByIdAsync(id, cancellationToken);
		if (invoice is null)
			return Result.Failure(InvoiceError.InvoiceNotFound);

		invoice.Status = request.Status;
		await _unitOfWork.CompleteAsync(cancellationToken);
		return Result.Success();

	}


	private void CalculateTotals(Invoice invoice)
	{
		invoice.SubTotal = invoice.Items.Sum(x => x.SalesTotal);
		invoice.DiscountAmount = invoice.Items.Sum(x => x.CalculatedDiscount);
		invoice.TaxAmount = invoice.Items.Sum(x => x.TaxAmount);
		invoice.TotalAmount = invoice.Items.Sum(x => x.NetTotal + x.TaxAmount);
	}

	private string GenerateInvoiceNumber()
	{
		var datePart = DateTime.UtcNow.ToString("yyyyMMdd");
		var randomPart = new Random().Next(100, 999);
		return $"INV-{datePart}-{randomPart}";
	}
}