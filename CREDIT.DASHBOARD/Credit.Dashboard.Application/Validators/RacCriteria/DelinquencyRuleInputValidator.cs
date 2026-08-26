using CREDIT.Application.DTO.Dto.RacCriteria.Input;
using FluentValidation;
using System.Linq;

namespace Credit.Dashboard.Application.Validators.RacCriteria
{
    public class DelinquencyRuleInputValidator : AbstractValidator<DelinquencyRuleInput>
    {
        public DelinquencyRuleInputValidator()
        {
            RuleFor(x => x.TimePeriod)
                .NotEmpty()
                .WithMessage("Time Period is required")
                .Must(BeValidTimePeriod)
                .WithMessage("Time Period must be one of: Past 1 month, Past 3 months, Past 6 months, Past 12 months");

            RuleFor(x => x.Bucket)
                .NotEmpty()
                .WithMessage("Bucket is required")
                .Must(BeValidBucket)
                .WithMessage("Bucket must be one of: 30d, 60d, 90d, 120d, 150d, 180+");

            RuleFor(x => x.MinOccurrences)
                .NotNull()
                .WithMessage("Min Occurrences is required")
                .GreaterThanOrEqualTo(0)
                .WithMessage("Min Occurrences must be greater than or equal to 0");
        }

        private bool BeValidTimePeriod(string timePeriod)
        {
            var validPeriods = new[] { "Past 1 month", "Past 3 months", "Past 6 months", "Past 12 months" };
            return validPeriods.Contains(timePeriod);
        }

        private bool BeValidBucket(string bucket)
        {
            var validBuckets = new[] { "30d", "60d", "90d", "120d", "150d", "180+" };
            return validBuckets.Contains(bucket);
        }
    }
}

