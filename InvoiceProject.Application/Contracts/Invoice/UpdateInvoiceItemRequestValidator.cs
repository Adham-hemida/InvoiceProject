using FluentValidation;

namespace InvoiceProject.Application.Contracts.Invoice;
public class UpdateInvoiceItemRequestValidator : AbstractValidator<UpdateInvoiceItemRequest>
{
	public UpdateInvoiceItemRequestValidator()
	{
		RuleFor(x => x.Quantity)
			.NotEmpty()
			.WithMessage("Quantity is required.")
			.GreaterThan(0)
			.WithMessage("Quantity must be greater than 0.");

		RuleFor(x => x.UnitPrice)
			.NotEmpty()
			.WithMessage("UnitPrice is required.")
			.GreaterThan(0)
			.WithMessage("UnitPrice must be greater than 0.");

		RuleFor(x => x.Discount)
			.GreaterThanOrEqualTo(0)
			.WithMessage("Discount must be greater than or equal to 0.")
			.LessThanOrEqualTo(100)
			.WithMessage("Discount must be less than or equal to 100.");

		RuleFor(x => x.TaxPercentage)
			.GreaterThanOrEqualTo(0)
			.WithMessage("TaxPercentage must be greater than or equal to 0.")
			.LessThanOrEqualTo(100)
			.WithMessage("TaxPercentage must be less than or equal to 100.");

		RuleFor(x => x.ProductId)
			.NotEmpty()
			.WithMessage("ProductId is required.");


	}
}
