using FluentValidation;

namespace InvoiceProject.Application.Contracts.Invoice;
public class ChangeStatusRequestValidator : AbstractValidator<ChangeStatusRequest>
{
	public ChangeStatusRequestValidator()
	{
		RuleFor(x => x.Status)
			.NotEmpty()
			.WithMessage("Status is required.");
	}
}
