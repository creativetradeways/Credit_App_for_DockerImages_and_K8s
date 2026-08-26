using CREDIT.Application.DTO.Dto.RacCriteria.Input;
using FluentValidation;
using System.Linq;

namespace Credit.Dashboard.Application.Validators.RacCriteria
{
    public class RacCriteriaInputValidator : AbstractValidator<RacCriteriaInput>
    {
        public RacCriteriaInputValidator()
        {
            RuleFor(x => x.ProviderId)
                .NotNull()
                .WithMessage("Provider Id is required")
                .GreaterThan(0)
                .WithMessage("Provider Id must be greater than 0");

            RuleFor(x => x.JobSectorId)
                .NotNull()
                .WithMessage("Job Sector Id is required")
                .GreaterThan(0)
                .WithMessage("Job Sector Id must be greater than 0");

            RuleFor(x => x.IsSaudi)
                .NotNull()
                .WithMessage("Is Saudi is required");

            RuleFor(x => x.ProductTypeId)
                .NotNull()
                .WithMessage("Product Type Id is required")
                .GreaterThan(0)
                .WithMessage("Product Type Id must be greater than 0");

            // Employment Criteria validations
            RuleFor(x => x.LengthOfServiceMonths)
                .GreaterThanOrEqualTo(0)
                .When(x => x.LengthOfServiceMonths.HasValue)
                .WithMessage("Length of Service Months must be greater than or equal to 0");

            RuleFor(x => x.MinSalary)
                .GreaterThanOrEqualTo(0)
                .When(x => x.MinSalary.HasValue)
                .WithMessage("Min Salary must be greater than or equal to 0");

            RuleFor(x => x.BasicToGrossPercentage)
                .InclusiveBetween(0, 100)
                .When(x => x.BasicToGrossPercentage.HasValue)
                .WithMessage("Basic to Gross Percentage must be between 0 and 100");

            // Max Finance Amount Rules validation
            RuleForEach(x => x.MaxFinanceAmountRules)
                .SetValidator(new MaxFinanceAmountRuleInputValidator())
                .When(x => x.MaxFinanceAmountRules != null && x.MaxFinanceAmountRules.Any());

            // Delinquency Rules validation
            RuleForEach(x => x.DelinquencyRules)
                .SetValidator(new DelinquencyRuleInputValidator())
                .When(x => x.DelinquencyRules != null && x.DelinquencyRules.Any());

            // Cheques validations
            RuleFor(x => x.MaxReturnedChequesAllowed)
                .GreaterThanOrEqualTo(0)
                .When(x => x.MaxReturnedChequesAllowed.HasValue)
                .WithMessage("Max Returned Cheques Allowed must be greater than or equal to 0");

            // Court Cases validations
            RuleFor(x => x.MaxActiveCourtCases)
                .GreaterThanOrEqualTo(0)
                .When(x => x.MaxActiveCourtCases.HasValue)
                .WithMessage("Max Active Court Cases must be greater than or equal to 0");

            // Write-off validation
            RuleFor(x => x.WriteOffAmount)
                .GreaterThanOrEqualTo(0)
                .When(x => x.WriteOffAmount.HasValue)
                .WithMessage("Write Off Amount must be greater than or equal to 0");

            // Credit Score validation
            RuleFor(x => x.MinCreditScore)
                .InclusiveBetween(300, 850)
                .When(x => x.MinCreditScore.HasValue)
                .WithMessage("Min Credit Score must be between 300 and 850");
        }
    }
}
