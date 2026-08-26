using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CREDIT.Application.Calculators.SahlCalculator
{
    public class SahlCalc3
    {

        public SahlOutputDto calculate(SahlInputDto dto, string JobSectorNameAr)
        {
            DateTime customerDOB = dto.DOB;
            string nationality = dto.isSaudi ?"سعودي" : "غير سعودي";
            string workPlace = JobSectorNameAr;
            double salary = Convert.ToDouble( dto.totalSalary);
            double mortgageObligation = Convert.ToDouble(dto.MortgageObligationsAmount);
            double nonMortgageObligation = Convert.ToDouble( dto.NonMortgageObligationsAmount);
            int loanTermMonths = dto.InstallmentMonths;
            double requestedLoan = Convert.ToDouble(dto.requestedLoanAmount);
            bool salaryTransfer = true; 
            bool hasMortgage = dto.MortgageObligationsAmount > 0; 
            bool redfSubsidy = dto.hasMortgageSupport;


            int age = DateTime.Now.Year - customerDOB.Year;
            if (DateTime.Now.DayOfYear < customerDOB.DayOfYear)
                age--;

            // Lookup tables
            Dictionary<string, double> employmentMultiplierTable = new Dictionary<string, double>
        {
            { "حكومي", 0.65 }, { "شبه حكومي", 0.65 }, { "عسكري", 0.65 }, { "خاص", 0.55 }
        };
            Dictionary<bool, double> mortgageMultiplierTable = new Dictionary<bool, double>
        {
            { true, 0.65 }, { false, 0.55 }
        };
            Dictionary<double, double> loanFlatRateTable = new Dictionary<double, double>
        {
            { 25000, 0.45 }, { 50000, 0.52 }, { 100000, 0.55 }
        };

            // DPR Lookup Table
            Dictionary<(string nationality, string workType, bool highSalary), double> dprTable = new Dictionary<(string, string, bool), double>
        {
            { ("سعودي", "متقاعد", false), 0.60 }, { ("سعودي", "حكومي", false), 0.65 }, { ("سعودي", "خاص", false), 0.55 },
            { ("سعودي", "شبه حكومي", false), 0.58 }, { ("سعودي", "اعالة", false), 0.50 }, { ("سعودي", "عسكري", false), 0.66 },
            { ("سعودي", "متقاعد", true), 0.62 }, { ("سعودي", "حكومي", true), 0.67 }, { ("سعودي", "خاص", true), 0.57 },
            { ("سعودي", "شبه حكومي", true), 0.60 }, { ("سعودي", "اعالة", true), 0.52 }, { ("سعودي", "عسكري", true), 0.68 },
            { ("غير سعودي", "حكومي", false), 0.50 }, { ("غير سعودي", "خاص", false), 0.48 }, { ("غير سعودي", "شبه حكومي", false), 0.49 },
            { ("غير سعودي", "مستشفى الحرس", false), 0.55 }, { ("غير سعودي", "حكومي", true), 0.52 }, { ("غير سعودي", "خاص", true), 0.50 },
            { ("غير سعودي", "شبه حكومي", true), 0.51 }, { ("غير سعودي", "مستشفى الحرس", true), 0.57 }
        };

            // Determine DPR value
            bool highSalary = salary > 25000;
            double dprValue = dprTable.ContainsKey((nationality, workPlace, highSalary))
                ? dprTable[(nationality, workPlace, highSalary)]
                : 0.50; // Default value if not found

            // Maximum Loan Eligibility Based on Age & Employment
            double maxLoan = (age >= 18 && age <= 60) ? 3000000 : (age >= 40 && age <= 69) ? 1000000 : 0;

            // Debt-to-Income Ratio (DTI)
            double totalObligations = mortgageObligation + nonMortgageObligation;
            double maxDTI = salary * dprValue;

            // Determine Available Loan Amount
            double availableLoanAmount = (maxDTI - totalObligations) * loanTermMonths;
            double maximumLoanAmount = Math.Min(availableLoanAmount, maxLoan);

            // Adjust Flat Rate dynamically
            double flatRate = loanFlatRateTable[25000];
            if (requestedLoan < 25000)
            {
                flatRate = loanFlatRateTable[25000];
            }
            else if (requestedLoan < 50000)
            {
                flatRate = loanFlatRateTable[50000];
            }
            else
            {
                flatRate = loanFlatRateTable[100000];
            }

            // Apply REDF Subsidy impact
            if (redfSubsidy)
            {
                flatRate -= 0.05;
                maximumLoanAmount *= 1.1;
            }

            // Apply Salary Transfer impact
            if (!salaryTransfer)
            {
                flatRate += 0.02;
            }

            // Apply Current Mortgage impact
            if (!hasMortgage)
            {
                flatRate -= 0.02;
            }

            // Monthly Installment Calculation
            double monthlyInstallment = maximumLoanAmount / loanTermMonths;

            // Ensure DTI does not exceed DPR limit
            if ((totalObligations + monthlyInstallment) > maxDTI)
            {
                maximumLoanAmount = (maxDTI - totalObligations) * loanTermMonths;
                monthlyInstallment = maximumLoanAmount / loanTermMonths;
            }

            // Total Profit Calculation
            double totalProfit = maximumLoanAmount * flatRate * (loanTermMonths / 12.0);

            // Total Loan Amount Calculation
            double totalLoanAmount = maximumLoanAmount + totalProfit;


            return new SahlOutputDto
            {
                AvailableLoanAmount = Convert.ToDecimal( availableLoanAmount),
                MonthlyPayment = Convert.ToDecimal(maximumLoanAmount / loanTermMonths),
                InterestAmount = Convert.ToDecimal(dprValue),
                TotalLoanAmount = Convert.ToDecimal(totalLoanAmount),
                MaxLoanAmount = Convert.ToDecimal(maximumLoanAmount)
            };


        }
    }
}
