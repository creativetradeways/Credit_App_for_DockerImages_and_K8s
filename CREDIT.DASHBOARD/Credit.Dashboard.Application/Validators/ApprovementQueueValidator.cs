using CREDIT.Core.Entities.Approval;
using FluentValidation;

namespace Credit.Dashboard.Application.Validators
{
	public class ApprovementQueueValidator : AbstractValidator<ApprovementQueue>
	{
		public ApprovementQueueValidator()
		{
			RuleFor(x => x.ProviderName).NotEmpty().WithMessage("Provider name is required.");
			RuleFor(x => x.QuotationNo).NotEmpty().WithMessage("Quotation number is required.");
			RuleFor(x => x.CreateUserName).NotEmpty().WithMessage("Email is required.");
			RuleFor(x => x.UserId).NotEmpty().WithMessage("User ID is required.");
			RuleFor(x => x.UserName).NotEmpty().WithMessage("User name is required.");
			RuleFor(x => x.ProductTypeId).GreaterThan(0).WithMessage("Product type ID is required.");
			//RuleFor(x => x.ReasonOfDecision).NotEmpty().When(x => x.ErrorCode == 1 || x.ErrorCode == 2).WithMessage("Reason of decision is required.");
		}
	}

}
