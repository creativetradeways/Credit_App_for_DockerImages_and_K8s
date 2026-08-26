using CREDIT.Application.Calculators.BasicCalculator.Model;
using CREDIT.Core.Enum;
using System.Globalization;

namespace CREDIT.Application.Calculators.BasicCalculator.Services
{
    public class FinanceCalculatorService
    {
        private readonly Dictionary<ProductTypeEnum, decimal> _fixedRates = new()
        {
            { ProductTypeEnum.PersonalLoan, 0.05m },
            { ProductTypeEnum.PropertyLoan, 0.0375m },
            { ProductTypeEnum.AutoLeasing, 0.05m }
        };

        private readonly Dictionary<JobSectorEnum, decimal> _deductionRatios = new()
        {
            { JobSectorEnum.Government, 0.3333m },
            { JobSectorEnum.QuasiGovernmental, 0.3333m },
            { JobSectorEnum.Private, 0.3333m },
            { JobSectorEnum.Military, 0.3333m },
            { JobSectorEnum.Retired, 0.25m },
            { JobSectorEnum.Other, 0.3333m }
        };

        public FinanceCalculatorOutput CalculateFullOutput(FinanceCalculatorInput input)
        {
            decimal fixedRate = _fixedRates[input.ProductType];
            decimal monthlyInstallment = CalculateMonthlyInstallment(input);
            decimal productLimit = CalculateProductLimit(monthlyInstallment, input.TenureInMonths, fixedRate, input.ProductType, input.CarValue, input.DownPayment);
            decimal profitAmount = CalculateProfitAmount(productLimit, fixedRate, input.TenureInMonths, input.ProductType);
            decimal grossAmount = CalculateGrossAmount(productLimit, profitAmount);
            decimal effectiveRate = CalculateEffectiveRate(input.ProductType, input.TenureInMonths);
            decimal apr = CalculateApr(input.ProductType);
            decimal? balloonPayment = CalculateBalloonPayment(input.ProductType, input.CarValue, input.HouseValue, productLimit); //For both Auto and Mortgage Loan
			decimal? downPaymentPercentage = CalculateDownPaymentPercentage(input.HouseValue, balloonPayment);

			// Update MonthlyInstallment for AutoLeasing after GrossAmount is calculated
			monthlyInstallment = CalculateMonthlyInstallment(input, grossAmount, input.ProductType);

			return new FinanceCalculatorOutput
			{
				ProductLimit = productLimit.ToString("N2", CultureInfo.InvariantCulture),
				ProfitAmount = profitAmount.ToString("N2", CultureInfo.InvariantCulture),
				GrossAmount = grossAmount.ToString("N2", CultureInfo.InvariantCulture),
				MonthlyInstallment = monthlyInstallment.ToString("N2", CultureInfo.InvariantCulture),
				EffectiveRate = (effectiveRate * 100m).ToString("N2", CultureInfo.InvariantCulture),
				Apr = (apr * 100m).ToString("N2", CultureInfo.InvariantCulture),
				BalloonPayment = balloonPayment?.ToString("N2", CultureInfo.InvariantCulture),
				FixedRate = (fixedRate * 100m).ToString("N2", CultureInfo.InvariantCulture),
				DownPaymentPercentage = downPaymentPercentage?.ToString("N2", CultureInfo.InvariantCulture)
			};
		}

        private decimal GetDeductionRatio(JobSectorEnum jobSector, bool hasMortgageLoan)
        {
            decimal baseRatio = _deductionRatios[jobSector];
            return hasMortgageLoan && jobSector != JobSectorEnum.Retired ? 0.65m : baseRatio;
        }
        private decimal CalculateMonthlyInstallment(FinanceCalculatorInput input, decimal grossAmount = 0m, ProductTypeEnum? productType = null)
        {
            productType ??= input.ProductType;

            return productType switch
            {
                ProductTypeEnum.PersonalLoan => input.NetSalary * GetDeductionRatio(input.EmployerClassification, false),
                ProductTypeEnum.PropertyLoan => input.NetSalary * (input.HasMortgageLoan ? 0.65m : 0.55m),
                ProductTypeEnum.AutoLeasing => grossAmount > 0 ? grossAmount / input.TenureInMonths : 0m,
                _ => throw new ArgumentException("Invalid product type.")
            };
        }

        private decimal CalculateProductLimit(decimal monthlyInstallment, int tenureInMonths, decimal fixedRate, ProductTypeEnum productType, decimal? carValue, decimal? downPayment)
        {
            return productType switch
            {
                ProductTypeEnum.PersonalLoan => CalculateProductLimit(monthlyInstallment, tenureInMonths, fixedRate),
                ProductTypeEnum.PropertyLoan => CalculateProductLimit(monthlyInstallment, tenureInMonths, fixedRate),
                ProductTypeEnum.AutoLeasing => CalculateAutoProductLimit(carValue, downPayment),
                _ => throw new ArgumentException("Invalid product type.")
            };
        }

        private decimal CalculateProductLimit(decimal monthlyInstallment, int tenureInMonths, decimal fixedRate)
        {
            decimal numerator = monthlyInstallment * tenureInMonths;
            decimal denominator = ((decimal)tenureInMonths / 12) * fixedRate + 1;
            return numerator / denominator;
        }

        private decimal CalculateAutoProductLimit(decimal? carValue, decimal? downPayment)
        {
            if (!carValue.HasValue || !downPayment.HasValue)
                throw new ArgumentException("Car Value and Down Payment are required for Auto Leasing.");
            return Math.Max(0, carValue.Value - downPayment.Value);
        }

        private decimal CalculateProfitAmount(decimal productLimit, decimal fixedRate, int tenureInMonths, ProductTypeEnum productType)
        {
            return productType switch
            {
                ProductTypeEnum.PersonalLoan => CalculateProfitAmount(productLimit, fixedRate, tenureInMonths),
                ProductTypeEnum.PropertyLoan => CalculateProfitAmount(productLimit, fixedRate, tenureInMonths),
                ProductTypeEnum.AutoLeasing => CalculateProfitAmount(productLimit, fixedRate, tenureInMonths),
                _ => throw new ArgumentException("Invalid product type.")
            };
        }

        private decimal CalculateProfitAmount(decimal productLimit, decimal fixedRate, int tenureInMonths)
        {
            return productLimit * fixedRate * (decimal)tenureInMonths / 12;
        }

        private decimal CalculateGrossAmount(decimal productLimit, decimal profitAmount)
        {
            return productLimit + profitAmount;
        }

        private decimal CalculateEffectiveRate(ProductTypeEnum productType, int tenureInMonths)
        {
            return productType switch
            {
                ProductTypeEnum.PersonalLoan => 0.0915m,
                ProductTypeEnum.PropertyLoan => 0.06025m,
                ProductTypeEnum.AutoLeasing => 0.0915m,
                _ => throw new ArgumentException("Invalid product type.")
            };
        }

        private decimal CalculateApr(ProductTypeEnum productType)
        {
            return productType switch
            {
                ProductTypeEnum.PersonalLoan => 0.0989m,
                ProductTypeEnum.PropertyLoan => 0.0629m,
                ProductTypeEnum.AutoLeasing => 0.0989m,
                _ => throw new ArgumentException("Invalid product type.")
            };
        }
		private decimal? CalculateDownPaymentPercentage(decimal? houseValue, decimal? balloonPayment)
        {
            if (houseValue.HasValue && balloonPayment.HasValue)
            {
                return (balloonPayment.Value / houseValue.Value) * 100m;
            }
            return null;
		}

		private decimal? CalculateBalloonPayment(ProductTypeEnum productType, decimal? carValue, decimal? houseValue, decimal? productLimit)
        {
            return productType == ProductTypeEnum.AutoLeasing && carValue.HasValue ? carValue.Value * 0.35m
                 : productType == ProductTypeEnum.PropertyLoan && houseValue.HasValue ? houseValue.Value - productLimit.Value
                 : null;
        }

        //private decimal? CalculateDownPaymentPayment(ProductTypeEnum productType, decimal? houseValue)
        //{
        //    return productType == ProductTypeEnum.PropertyLoan && houseValue.HasValue ? carValue.Value * 0.35m : null;
        //}

    }
}