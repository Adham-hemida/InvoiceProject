using FluentValidation;

namespace InvoiceProject.Application.Contracts.Customer;
public class CustomerRequestValidator : AbstractValidator<CustomerRequest>
{
	public CustomerRequestValidator()
	{
		RuleFor(x=>x.Name)
			.NotEmpty()
			.WithMessage("Customer name is required.")
			.Length(3,100)
			.WithMessage("Customer name minLength is 3 and maxLength 100 characters.");

		RuleFor(x => x.Type)
			.NotEmpty()
			.WithMessage("Customer type is required.")
			.MaximumLength(25)
			.WithMessage("Customer type minLength 3 and maxLength 25 characters.");

		RuleFor(x => x.Phone)
			.MaximumLength(25)
			.WithMessage("Customer phone maxLength 25 characters.");

		RuleFor(x => x.City)
			.MaximumLength(25)
			.WithMessage("Customer city maxLength 25 characters.");

		RuleFor(x => x.Governate)
			.MaximumLength(25)
			.WithMessage("Customer governate maxLength 25 characters.");

		RuleFor(x => x.Street)
			.MaximumLength(25)
			.WithMessage("Customer street maxLength 25 characters.");

		RuleFor(x => x.TaxNumber)
			.MaximumLength(25)
			.WithMessage("Customer tax number maxLength 25 characters.");

	   RuleFor(x => x.NationalId)
           	.Matches(@"^\d{14}$")
	        .WithMessage("National ID must be 14 digits.");
	}
}
