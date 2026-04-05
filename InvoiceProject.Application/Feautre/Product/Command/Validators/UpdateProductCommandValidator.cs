using FluentValidation;
using InvoiceProject.Application.Feautre.Product.Command.Models;

namespace InvoiceProject.Application.Feautre.Product.Command.Validators;
public class UpdateProductCommandValidator :AbstractValidator<UpdateProductCommand>
{
	public UpdateProductCommandValidator()
	{
		RuleFor(x=>x.id).NotEmpty()
			.WithMessage("Id is Requirred");
	}
}
