using FluentValidation;
using InvoiceProject.Application.Feautre.Product.Command.Models;

namespace InvoiceProject.Application.Feautre.Product.Command.Validators;
public class AddProductCommandValidator : AbstractValidator<AddProductCommand>
{
	public AddProductCommandValidator()
	{
		//RuleFor(x => x.ProductRequest)
	 //  .NotNull()
		//.NotEmpty()
	 //  .WithMessage("Product data is required");


		RuleFor(x => x.Name)
			.NotEmpty()
			.WithMessage("Name Should not be empty")
			.Length(3, 150)
			.WithMessage("Name length between 3 and 150 character");

		RuleFor(x => x.Code)
			.NotEmpty()
			.WithMessage("Code Should not be empty")
			.Length(3, 150)
			.WithMessage("Code length between 3 and 150 character");

		RuleFor(x => x.UnitPrice)
			.NotEmpty()
			.WithMessage("UnitPrice Should not be empty")
			.GreaterThan(0)
			.WithMessage("Price Should be more than 0");

		RuleFor(x => x.StockQuantity)
		.NotEmpty()
		.WithMessage("StockQuantity Should not be empty")
		.GreaterThanOrEqualTo(0)
		.WithMessage("StockQuantity Should not be negative");

	}
}
