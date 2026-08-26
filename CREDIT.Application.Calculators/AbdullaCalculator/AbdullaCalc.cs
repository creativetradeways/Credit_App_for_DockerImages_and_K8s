using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CREDIT.Application.Calculators.AbdullaCalculator.CreditHistory;
using CREDIT.Application.Calculators.AbdullaCalculator.EmployerInfo;
using CREDIT.Application.Calculators.AbdullaCalculator.Offer;
using Microsoft.VisualBasic;
using Newtonsoft.Json;
using Serilog;

namespace CREDIT.Application.Calculators.AbdullaCalculator
{
    public class AbdullaCalc
    {
        public OfferOutputDto Calculate(AbdullaCalcInputDto input, string fundingType)
        {
            EmployerInfoOutputDto employerInfoOutput = GetEmployerInfo(input);
            CreditHistoryOutputDto creditHistoryOutput = GetCreditHistory(input, employerInfoOutput);

            Log.Information("AbdullahCalculator funding:{fundingType} result of GetCreditHistory: {@creditHistoryOutput}", fundingType, creditHistoryOutput);

            OfferOutputDto offerOutput = GetMaxOffer(input, creditHistoryOutput);

            Log.Information("AbdullahCalculator  funding:{fundingType}  result of GetMaxOffer: {@OfferOutput}", fundingType, offerOutput);

            if (input.LoanAmount >= offerOutput.ProductLimit)
            {
                Log.Information("AbdullahCalculator  funding:{fundingType}  returning Output without calling CalcOfferIfLoanRequiredLessThanProductLimit because input.LoanAmount >= offerOutput.ProductLimit, i.e. LoanAmount: {LoanAmount} and ProductLimit: {ProductLimit}", fundingType, input.LoanAmount, offerOutput.ProductLimit);
                return offerOutput;
            }
            else
            {
                Log.Information(
     "AbdullahCalculator  funding:{fundingType} CalcOfferIfLoanRequiredLessThanProductLimit going to be executed and ProductLimit is: {ProductLimit}", fundingType,
     offerOutput.ProductLimit);

                CalcOfferIfLoanRequiredLessThanProductLimit(input, offerOutput);
                
                Log.Information(
      "AbdullahCalculator  funding:{fundingType} CalcOfferIfLoanRequiredLessThanProductLimit is executed and ProductLimit is : {prodcutlimit}", fundingType,
      offerOutput.ProductLimit);

                return offerOutput;
            }
        }

        private static void CalcOfferIfLoanRequiredLessThanProductLimit(AbdullaCalcInputDto input, OfferOutputDto offerOutput)
        {
            offerOutput.ProductLimit = input.LoanAmount;
            offerOutput.ProfitAmount = input.LoanAmount * input.FlatRateYearly * (input.TenureInMonths / 12);
            offerOutput.FlatRate = input.FlatRateYearly;
            offerOutput.GrossAmount = input.LoanAmount + offerOutput.ProfitAmount;
            offerOutput.ProcessingFees = input.ProductType == Core.Enum.ProductTypeEnum.PropertyLoan ? offerOutput.ProductLimit * 0.01m : offerOutput.ProductLimit * 0.005m;//offerOutput.ProductLimit * input.FlatRateYearly;

            // Guard against division by zero
            if (input.TenureInMonths <= 0)
            {
                offerOutput.MonthlyInstallment = 0m;
            }
            else
            {
                offerOutput.MonthlyInstallment = offerOutput.GrossAmount / input.TenureInMonths;
            }
            
            offerOutput.VATOfProcessingFees = offerOutput.ProcessingFees * input.Vat;
            
            // Calculate DebtAmortizationRatioYearly with validation
            offerOutput.DebtAmortizationRatioYearly = CalculateDebtAmortizationRatioSafe(
                input.TenureInMonths, 
                offerOutput.MonthlyInstallment, 
                offerOutput.ProductLimit);
        }

        private static decimal CalculateDebtAmortizationRatioSafe(int tenureInMonths, decimal monthlyInstallment, decimal productLimit)
        {
            // Validate inputs before calling Financial.Rate()
            if (tenureInMonths <= 0 || monthlyInstallment <= 0 || productLimit <= 0)
            {
                return 0m;
            }

            try
            {
                double rate = Financial.Rate(
                    tenureInMonths, 
                    (double)monthlyInstallment, 
                    (double)productLimit * -1);
                
                double annualRate = rate * 12;
                
                // Validate the result is reasonable (between 0% and 100%)
                if (annualRate < 0 || annualRate > 1.0)
                {
                    return 0m;
                }
                
                return Convert.ToDecimal(annualRate);
            }
            catch (ArgumentException)
            {
                // Financial.Rate cannot converge, return 0
                return 0m;
            }
        }

        private static OfferOutputDto GetMaxOffer(AbdullaCalcInputDto input, CreditHistoryOutputDto creditHistoryOutput)
        {
            OfferCalc offerCalc = new OfferCalc();
            OfferInputDto offerInput = new OfferInputDto
            {
                TenureInMonths = input.TenureInMonths,
                FlatRateYearly = input.FlatRateYearly,
                Vat = input.Vat,
                InstallmentFinalAvailableDecision = creditHistoryOutput.InstallmentFinalAvailableDecision
            };
            OfferOutputDto offerOutput = offerCalc.CalculateMaxOffer(offerInput, input);
            return offerOutput;
        }

        private static CreditHistoryOutputDto GetCreditHistory(AbdullaCalcInputDto input, EmployerInfoOutputDto employerInfoOutputDto)
        {
            CreditHistoryCalc creditHistoryCalc = new CreditHistoryCalc();
            CreditHistoryInputDto creditHistoryInput = new CreditHistoryInputDto
            {
                IsSaudi = input.isSaudi,
                JobSector = (Core.Enum.JobSectorEnum)input.JobSectorId,
                NetSalary = employerInfoOutputDto.NetSalary,
                PersonalFinance = input.PersonalFinance,
                BuyNowPayLater = input.BuyNowPayLater,
                CarLeasing = input.CarLeasing,
                CreditCard = input.CreditCard,
                Mortgage = input.Mortgage,
                MortgageRedf = input.MortgageRedf,
                ProductType = input.ProductType,
                ExpensesPercentage = input.ExpensesPercentage,
            };
            CreditHistoryOutputDto creditHistoryOutput = creditHistoryCalc.CalculateCreditHistory(creditHistoryInput);
            return creditHistoryOutput;
        }

        private static EmployerInfoOutputDto GetEmployerInfo(AbdullaCalcInputDto input)
        {
            EmployerInfoCalc employerInfoCalc = new EmployerInfoCalc();
            EmployerInfoInputDto employerInfoinput = new EmployerInfoInputDto
            {
                isSaudi = input.isSaudi,
                DOB = input.DOB,
                JobSectorId = input.JobSectorId,
                MilitaryJobId = input.MilitaryJobId,
                JoinDate = input.JoinDate,
                BasicWage = input.BasicWage,
                HousingAllowance = input.HousingAllowance,
                TransAllowance = input.TransAllowance,
                OtherAllowance = input.OtherAllowance,
                HasAdditionalIncome = input.HasAdditionalIncome,
                NetAdditionalIncome = input.NetAdditionalIncome,
                HasMortgageLoan = input.HasMortgageLoan,
                MonthlySupportAmount = input.MonthlySupportAmount
            };
            EmployerInfoOutputDto employerInfoOutputDto = employerInfoCalc.CalculateEmployerInfo(employerInfoinput);
            return employerInfoOutputDto;
        }
    }
}
