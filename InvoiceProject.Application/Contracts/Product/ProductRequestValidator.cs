using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InvoiceProject.Application.Contracts.Product;
public class ProductRequestValidator : AbstractValidator<ProductRequest>
{
	public ProductRequestValidator()
	{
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

