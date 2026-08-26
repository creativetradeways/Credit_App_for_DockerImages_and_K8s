using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CREDIT.Application.Calculators.SahlCalculator
{
    public class SahlCalc2
    {
        public decimal MaxTotalDeductionPercentage(SahlInputDto application)
        {
            var key = (
                application.isSaudi,
                application.jobSector,
                application.hasLoansCommitment,
                application.hasMortgageSupport,
                application.totalSalary > 15000
            );

            return SahlDictionaries.maxDeductionRatios.TryGetValue(key, out decimal ratio) ? ratio : 0;
        }

        public decimal MaxPersonalDeductionPercentage(SahlInputDto application)
        {
            var key = (
                application.isSaudi,
                application.jobSector,
                application.hasLoansCommitment,
                application.hasMortgageSupport,
                application.totalSalary > 25000
            );

            return SahlDictionaries.maxDeductionRatios.TryGetValue(key, out decimal ratio) ? ratio : 0;
        }

        public decimal AvailableLoanAmount(SahlInputDto application, decimal preliminaryLoan)
        {
            if (preliminaryLoan == 0) return 0;

            var key = (application.jobSector, application.isSaudi);
            decimal maxLoanLimit = SahlDictionaries.maxLoanLimitsForJobSectors.ContainsKey(key) ?
                SahlDictionaries.maxLoanLimitsForJobSectors[key] : 0;

            if (application.requestedLoanAmount == 0)
                return Math.Min(preliminaryLoan, maxLoanLimit);

            if (application.requestedLoanAmount > 0 && application.requestedLoanAmount <= Math.Min(preliminaryLoan, maxLoanLimit))
                return application.requestedLoanAmount;

            return Math.Min(preliminaryLoan, maxLoanLimit);
        }

        public decimal CalculateMonthlyPayment(decimal availableLoan, decimal loanTermMonths)
        {
            return availableLoan / loanTermMonths;
        }

        public decimal CalculateInterestAmount(decimal loanTermMonths, decimal interestRate, decimal availableLoan)
        {
            return loanTermMonths / 12 * (interestRate / 100) * availableLoan;
        }

        public decimal CalculateTotalMonthlyPayment(decimal availableLoan, decimal interestAmount)
        {
            return availableLoan + interestAmount;
        }

        public SahlOutputDto GetOutput(SahlInputDto application)
        {
            decimal maxDeduction = MaxTotalDeductionPercentage(application);
            decimal preliminaryLoan = maxDeduction * application.totalSalary * application.InstallmentMonths;
            decimal availableLoan = AvailableLoanAmount(application, preliminaryLoan);
            decimal monthlyPayment = CalculateMonthlyPayment(availableLoan, application.InstallmentMonths);
            decimal interestAmount = CalculateInterestAmount(application.InstallmentMonths, 9m, availableLoan); // 9% assumed interest
            decimal totalLoan = CalculateTotalMonthlyPayment(availableLoan, interestAmount);

            return new SahlOutputDto
            {
                AvailableLoanAmount = availableLoan,
                MonthlyPayment = monthlyPayment,
                InterestAmount = interestAmount,
                TotalLoanAmount = totalLoan,
                MaxLoanAmount = preliminaryLoan
            };
        }
    }
}
