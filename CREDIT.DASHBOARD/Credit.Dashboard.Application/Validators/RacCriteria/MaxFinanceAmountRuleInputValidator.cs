using CREDIT.Application.DTO.Dto.RacCriteria.Input;
using FluentValidation;

namespace Credit.Dashboard.Application.Validators.RacCriteria
{
    public class MaxFinanceAmountRuleInputValidator : AbstractValidator<MaxFinanceAmountRuleInput>
    {
        public MaxFinanceAmountRuleInputValidator()
        {
            RuleFor(x => x.SalaryFrom)
                .NotNull()
                .WithMessage("Salary From is required")
                .GreaterThanOrEqualTo(0)
                .WithMessage("Salary From must be greater than or equal to 0");

            RuleFor(x => x.SalaryTo)
                .NotNull()
                .WithMessage("Salary To is required")
                .GreaterThan(0)
                .WithMessage("Salary To must be greater than 0")
                .GreaterThan(x => x.SalaryFrom)
                .When(x => x.SalaryFrom.HasValue)
                .WithMessage("Salary To must be greater than Salary From");

            RuleFor(x => x.AmountFormula)
                .NotEmpty()
                .WithMessage("Amount Formula is required")
                .MaximumLength(500)
                .WithMessage("Amount Formula must not exceed 500 characters");
        }
    }
}
