using FluentValidation;

namespace InvoiceProject.Application.Contracts.Invoice;
public class InvoiceRequestValidator : AbstractValidator<InvoiceRequest>
{
	public InvoiceRequestValidator()
	{
		RuleFor(x => x.CustomerId)
			.NotEmpty()
			.WithMessage("CustomerId is required.");

		RuleFor(x => x.Status)
			.NotEmpty()
			.WithMessage("Status is required.")
			.Length(3, 20)
			.WithMessage("Status must be between 3 and 20 characters.");

		RuleFor(x => x.Items)
			.NotEmpty()
			.WithMessage("At least one invoice item is required.");

		RuleForEach(x => x.Items)
			.SetInheritanceValidator(v => v.Add(
				new InvoiceItemRequestValidator()
				));

	}
}
