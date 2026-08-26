using CREDIT.Application.Calculators.AbdullaCalculator.Offer;
using CREDIT.Core.Dto.Integraion.Funding;
using CREDIT.Core.Entities.Inquiry;
using CREDIT.Core.Enum;
using CREDIT.Core.Global;
using CREDIT.Core.Utilities;
using CREDIT.Integration.Core.Dto.Integeration.Dakhlee;
using CREDIT.Integration.Core.Entities.Integeration.Simah;
using Serilog;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CREDIT.Application.Calculators.AbdullaCalculator
{
    public class AbdullaCalcHelper
    {
        public static InitialFundingResponseDto CallAbdullahCalculatorForInitialFunding(
            InquiryRequest inquiry, 
            decimal flatRate)
        {
            if (flatRate <= 0)
                throw new AppException(ExceptionEnum.FlatRateNotValid);

            InitialFundingResponseDto result;
            AbdullaCalcInputDto input = CreateAbdullaCalcInputDtoForInitialFunding(inquiry, flatRate);
            Log.Information("AbdullahCalculator funding:INITIAL main INPUT data Calculated by CreateAbdullaCalcInputDtoForInitialFunding : {@input}", input);
            AbdullaCalc calc = new AbdullaCalc();
            OfferOutputDto offerOutput = calc.Calculate(input, "Initial");
            result = GetInitialFundingResponseFromAbdullaCalc(input, offerOutput);
            return result;
        }

        public static FundingResponseDto CallAbdullahCalcForFunding(
            InquiryRequest inquiry, 
            DakhleeResponseModel dakhleResult, 
            SimahClient simahData,
            decimal flatRate)
        {
            if (flatRate <= 0)
            {
                //Serilog.Log.Error(new AppException(ExceptionEnum.FlatRateNotValid).Message);
                //return null;
                throw new AppException(ExceptionEnum.FlatRateNotValid);
            }

            FundingResponseDto result;
            AbdullaCalcInputDto input = CreateAbdullaCalcInputDtoForFunding(inquiry, dakhleResult, simahData, flatRate);
            Log.Information("AbdullahCalculator funding:FINAL main INPUT data Calculated by CreateAbdullaCalcInputDtoForFunding : {@input}", input);
            AbdullaCalc calc = new AbdullaCalc();
            OfferOutputDto offerOutput = calc.Calculate(input, "Final");
            result = GetFundingResponseFromAbdullahCalc(input, offerOutput);
            return result;
        }
        
        
        #region Private

        private static FundingResponseDto GetFundingResponseFromAbdullahCalc(AbdullaCalcInputDto input, OfferOutputDto offerOutput)
        {
            return new FundingResponseDto
            {
                LoanStartDate = DateTime.Now,
                LoanEndDate = DateTime.Now.AddMonths(input.TenureInMonths),
                TotalAmountFinancing = Math.Round(offerOutput.ProductLimit, 2),
                AmountFinancing = Math.Round(offerOutput.ProductLimit, 2),
                MonthlyPayment = Math.Round(offerOutput.MonthlyInstallment, 2),
                MaxLimitOfFinancing = Math.Round(offerOutput.GrossAmount, 2),
                AnnualInterest = Math.Round(offerOutput.ProfitAmount, 2),
                FlatRate = input.FlatRateYearly,
                AdminFees = Math.Round(offerOutput.ProcessingFees, 2),
                QuotationNo = "1144558899"
            };
        }

        private static AbdullaCalcInputDto CreateAbdullaCalcInputDtoForFunding(
            InquiryRequest inquiry,
            DakhleeResponseModel dakhleResult,
            SimahClient simahData,
            decimal flatRate)
        {
            var input = new AbdullaCalcInputDto
            {
                ProductType = (ProductTypeEnum)inquiry.ProductTypeId,
                TenureInMonths =
                    (ProductTypeEnum)inquiry.ProductTypeId == ProductTypeEnum.PropertyLoan
                        ? inquiry.FinancePeriod * 12
                        : inquiry.FinancePeriod,

                isSaudi = inquiry.ClientId.StartsWith("1"),
                DOB = Age.ConvertStringToDate_dd_MM_yyyy(inquiry.ClientDateOfBirth),

                // Employment date - use Dakhlee for government, inquiry for GOSI
                JoinDate = dakhleResult.IsGoverment && dakhleResult.AgencyEmploymentDate != default
                    ? dakhleResult.AgencyEmploymentDate
                    : inquiry.DateOfJoiningWork,

                // Use Dakhlee job sector (more accurate than inquiry)
                JobSectorId = (JobSectorEnum)inquiry.JobSectorCode,
                MilitaryJobId = inquiry.MilitaryRankCode,

                // SIMAH obligations (verified third-party data)
                PersonalFinance = SimahUtilities.SafeConvertToDecimal(simahData.PersonalLoan, "PersonalLoan"),
                CarLeasing = SimahUtilities.SafeConvertToDecimal(simahData.AutoleaseLoan, "AutoleaseLoan"),
                Mortgage = SimahUtilities.SafeConvertToDecimal(simahData.PropertyLoan, "PropertyLoan"),
                HasMortgageLoan = SimahUtilities.SafeConvertToDecimal(simahData.PropertyLoan, "PropertyLoan") > 0,
                CreditCard = SimahUtilities.SafeConvertToDecimal(simahData.CreditCardLoan, "CreditCardLoan"),
                BuyNowPayLater = SimahUtilities.SafeConvertToDecimal(simahData.BuyNowPayLater, "BuyNowPayLater"),

                // Inquiry-specific fields (not available in third-party)
                MonthlySupportAmount = inquiry.MonthlySupportAmount,
                MortgageRedf = inquiry.MortgageRedf,
                HasAdditionalIncome = inquiry.HasAdditionalIncome,
                NetAdditionalIncome = inquiry.AnnualNetAdditionalIncome,

                Vat = 0.15m,
                FlatRateYearly = flatRate
            };

            /* =======================
               Salary & Allowances
               ======================= */

            input.BasicWage = dakhleResult.CalculatedBasicSalary;

            if (dakhleResult.IsGoverment)
            {
                // Government: Dakhlee provides TotalAllownces (combined), not split allowances
                // Use inquiry allowances as Dakhlee doesn't provide separate values
                input.HousingAllowance = inquiry.HousingAllowance;
                input.OtherAllowance = inquiry.OtherAllowance;
                input.TransAllowance = inquiry.TransportationAllowance; // Not in Dakhlee
            }
            else
            {
                // GOSI: Use Dakhlee data directly (verified)
                input.HousingAllowance = dakhleResult.HousingAllowance;
                input.OtherAllowance = dakhleResult.OtherAllowance;
                input.TransAllowance = inquiry.TransportationAllowance; // Not in Dakhlee
            }

            /* =======================
               Gross Salary
               ======================= */

            decimal inquiryAdditions =
                inquiry.MonthlySupportAmount +
                (inquiry.AnnualNetAdditionalIncome / 12);

            // Use Dakhlee's calculated gross (verified) + inquiry additions
            input.GrossSalary = dakhleResult.CalculatedGrossSalary + inquiryAdditions;

            /* =======================
               Deductions & Net Salary
               ======================= */

            if (dakhleResult.IsGoverment)
            {
                // Government: Dakhlee's CalculatedNetSalary already has TotalDeductions applied
                // Add inquiry additions (government typically doesn't deduct from support/additional income)
                input.NetSalary = dakhleResult.CalculatedNetSalary + inquiryAdditions;
                input.GosiDeductions = 0m; // Government doesn't have GOSI deductions
            }
            else
            {
                // GOSI: Calculate deductions and net salary
                input.GosiDeductions = CalcDeduction(input);
                input.NetSalary = input.GrossSalary - input.GosiDeductions;
            }

            /* =======================
               Expenses Policy
               ======================= */

            input.ExpensesPercentage =
                inquiry.CalcExpencesPercentage(
                    input.NetSalary,
                    input.GrossSalary,
                    out decimal totalMonthlyExpenses);

            input.AcceptMonthlyExpensesAtPolicy =
                totalMonthlyExpenses < input.GrossSalary;

            /* =======================
               Loan Amount
               ======================= */

            input.LoanAmount =
                (ProductTypeEnum)inquiry.ProductTypeId switch
                {
                    ProductTypeEnum.PropertyLoan => inquiry.PropertyValue- inquiry.DownPaymentAmount,
                    ProductTypeEnum.AutoLeasing =>
                        inquiry.VehicleValue > 0
                            ? inquiry.VehicleValue - inquiry.DownPaymentAmount
                            : inquiry.LoanAmount - inquiry.DownPaymentAmount,
                    ProductTypeEnum.PersonalLoan => inquiry.LoanAmount,
                    ProductTypeEnum.CreditCard => 0,
                    _ => inquiry.LoanAmount
                };

            return input;
        }

        private static AbdullaCalcInputDto CreateAbdullaCalcInputDtoForInitialFunding(InquiryRequest inquiry, decimal flatRate)
        {
            AbdullaCalcInputDto input = new AbdullaCalcInputDto();

            #region test code commented
            //input.ProductType = (ProductTypeEnum)inquiry.ProductTypeId;
            //input.TenureInMonths = inquiry.FinancePeriod;
            //input.isSaudi = inquiry.ClientId.StartsWith("1");
            //input.DOB = DateTime.ParseExact(inquiry.ClientDateOfBirth, "dd-MM-yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None);

            //input.JoinDate = DateTime.Now;
            //input.BasicWage = 10000;
            //input.HousingAllowance = 2000;
            //input.TransAllowance = 1000;
            //input.OtherAllowance = 0;

            //input.JobSectorId = JobSectorEnum.Private;
            //input.MilitaryJobId = null;

            //input.PersonalFinance = 1000;
            //input.CarLeasing = 0;
            //input.Mortgage = 0;
            //input.HasMortgageLoan = true;
            //input.MonthlySupportAmount = 1000;
            //input.MortgageRedf = 2000;
            //input.CreditCard = 0;
            //input.BuyNowPayLater = 0;
            //input.ExpensesPercentage = CalcExpencesPercentage(2000, input.BasicWage, input.HousingAllowance,
            //input.TransAllowance, input.OtherAllowance, input.MonthlySupportAmount);

            //input.HasAdditionalIncome = false;
            //input.NetAdditionalIncome = 0;
            //input.Vat = 0.15m;
            //input.FlatRateYearly = 0.01m; 
            #endregion


            input.ProductType = (ProductTypeEnum)inquiry.ProductTypeId;


            input.TenureInMonths = inquiry.FinancePeriod;

            input.isSaudi = inquiry.ClientId.StartsWith("1");
            input.DOB = Age.ConvertStringToDate_dd_MM_yyyy(inquiry.ClientDateOfBirth);

            input.JoinDate = inquiry.DateOfJoiningWork;
            input.BasicWage = inquiry.BasicMonthlySalary;
            input.HousingAllowance = inquiry.HousingAllowance;
            input.TransAllowance = inquiry.TransportationAllowance;
            input.OtherAllowance = inquiry.OtherAllowance;

            input.JobSectorId = (JobSectorEnum)inquiry.JobSectorCode;
            input.MilitaryJobId = inquiry.MilitaryRankCode;

            input.PersonalFinance = inquiry.PersonalFinance;
            input.CarLeasing = inquiry.MonthlyCarObligation;
            input.Mortgage = inquiry.Mortgage;
            input.HasMortgageLoan = inquiry.Mortgage > 0;
            input.MonthlySupportAmount = inquiry.MonthlySupportAmount;
            input.MortgageRedf = inquiry.MortgageRedf;

            input.CreditCard = inquiry.CreditCardsLimit;
            input.BuyNowPayLater = inquiry.ConsumerFinance;

            input.GrossSalary = CalcGrossSalaryForInitialFuding(inquiry, input);
            input.GosiDeductions = CalcDeduction(input);
            input.NetSalary = input.GrossSalary - input.GosiDeductions;

            input.ExpensesPercentage = inquiry.CalcExpencesPercentage(input.NetSalary, input.GrossSalary, out decimal totalMonthlyExpenses);
            input.AcceptMonthlyExpensesAtPolicy = totalMonthlyExpenses >= input.GrossSalary ? false : true;

            input.HasAdditionalIncome = inquiry.HasAdditionalIncome;
            input.NetAdditionalIncome = inquiry.AnnualNetAdditionalIncome;

            input.Vat = 0.15m;
            input.FlatRateYearly = flatRate;// 0.01m;

            if ((ProductTypeEnum)inquiry.ProductTypeId == ProductTypeEnum.PropertyLoan)
                input.LoanAmount = inquiry.PropertyValue-inquiry.DownPaymentAmount;
            else if ((ProductTypeEnum)inquiry.ProductTypeId == ProductTypeEnum.AutoLeasing)
                input.LoanAmount = inquiry.VehicleValue > 0 ? inquiry.VehicleValue - inquiry.DownPaymentAmount : inquiry.LoanAmount - inquiry.DownPaymentAmount;
            else if ((ProductTypeEnum)inquiry.ProductTypeId == ProductTypeEnum.PersonalLoan)
                input.LoanAmount = inquiry.LoanAmount;
            else if ((ProductTypeEnum)inquiry.ProductTypeId == ProductTypeEnum.CreditCard)
                input.LoanAmount = 0;

            return input;
        }

        private static decimal CalcGrossSalaryForInitialFuding(InquiryRequest inquiry, AbdullaCalcInputDto input)
        {
            return inquiry.BasicMonthlySalary + inquiry.HousingAllowance + inquiry.TransportationAllowance +
                inquiry.OtherAllowance + inquiry.MonthlySupportAmount + (inquiry.AnnualNetAdditionalIncome / 12);
        }

        private static decimal CalcDeduction(AbdullaCalcInputDto input)
        {
            if (!input.isSaudi)
                return 0;
            else
            {
                if (input.JobSectorId == JobSectorEnum.Military || input.JobSectorId == JobSectorEnum.Government)
                    return (input.BasicWage + input.HousingAllowance) * 9.25m / 100;
                else if (input.JobSectorId == JobSectorEnum.Private || input.JobSectorId == JobSectorEnum.QuasiGovernmental)
                    return (input.BasicWage + input.HousingAllowance) * 9.75m / 100;
            }
            return 0;
        }        

        private static InitialFundingResponseDto GetInitialFundingResponseFromAbdullaCalc(AbdullaCalcInputDto input, OfferOutputDto offerOutput)
        {
            return new InitialFundingResponseDto
            {
                LoanStartDate = DateTime.Now,
                LoanEndDate = DateTime.Now.AddMonths(input.TenureInMonths),
                TotalAmountFinancing = Math.Round(offerOutput.ProductLimit, 2),
                AmountFinancing = Math.Round(offerOutput.ProductLimit, 2),
                MonthlyPayment = Math.Round(offerOutput.MonthlyInstallment, 2),
                MaxLimitOfFinancing = Math.Round(offerOutput.GrossAmount, 2),
                AnnualInterest = Math.Round(offerOutput.ProfitAmount, 2),
                FlatRate = input.FlatRateYearly,
                AdminFees = Math.Round(offerOutput.ProcessingFees, 2),
                QuotationNo = "1144558899"
            };
        }
        #endregion
    }
}
