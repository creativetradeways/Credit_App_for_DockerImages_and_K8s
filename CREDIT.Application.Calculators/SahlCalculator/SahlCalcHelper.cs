using CREDIT.Core.Dto.Integraion.Funding;
using CREDIT.Core.Entities.Inquiry;
using CREDIT.Core.Entities.Providers;
using CREDIT.Core.Enum;
using CREDIT.Core.Utilities;
using CREDIT.Integration.Core.Dto.Integeration.Dakhlee;
using CREDIT.Integration.Core.Dto.Integeration.Simah.OutPut;
using CREDIT.Integration.Core.Entities.Integeration.Simah;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CREDIT.Application.Calculators.SahlCalculator
{
    public class SahlCalcHelper
    {
        public static FundingResponseDto CallSahlCalculatorForFunding(InquiryRequest inquiry, Provider provider,
            SimahClient simahData, DakhleeResponseModel dakhleResult)
        {
            FundingResponseDto result;
            SahlInputDto input = SahlCalcHelper.CreateSahlInputDtoForFunding(inquiry, simahData, dakhleResult);

            SahlOutputDto sahloutput = null;
            if (provider.Key == "dashboard1")
            {
                SahlCalc calc = new SahlCalc();
                sahloutput = calc.GetOutput(input);
            }
            //else if (provider.Key == "dashboard2")
            //{
            //    SahlCalc2 calc = new SahlCalc2();
            //    sahloutput = calc.GetOutput(input);
            //}
            //else if (provider.Key == "dashboard3")
            //{
            //    SahlCalc3 calc = new SahlCalc3();
            //    sahloutput = calc.calculate(input, inquiry.JobSector.NameAr);
            //}

            result = SahlCalcHelper.CreateFundingResponseDtoForSahl(input, sahloutput);
            return result;
        }

        public static FundingResponseDto CreateFundingResponseDtoForSahl(SahlInputDto input, SahlOutputDto sahloutput)
        {
            FundingResponseDto result;
            result = new FundingResponseDto
            {
                LoanStartDate = DateTime.Now,
                LoanEndDate = DateTime.Now.AddMonths(input.InstallmentMonths),
                TotalAmountFinancing = sahloutput.AvailableLoanAmount,
                AmountFinancing = sahloutput.AvailableLoanAmount,
                MonthlyPayment = sahloutput.MonthlyPayment,
                MaxLimitOfFinancing = sahloutput.MaxLoanAmount,
                AnnualInterest = sahloutput.AnnualInterest,
                QuotationNo = "1144558899" //todo: change later
            };
            return result;
        }

        public static SahlInputDto CreateSahlInputDtoForFunding(InquiryRequest inquiry, SimahClient simahData, DakhleeResponseModel dakhleResult)
        {
            SahlInputDto input = new SahlInputDto();
            input.InstallmentMonths = inquiry.FinancePeriod;
            input.jobSector = (JobSectorEnum)inquiry.JobSectorCode;
            input.isSaudi = inquiry.ClientId.StartsWith("1");
            input.hasLoansCommitment = SimahUtilities.SafeConvertToDecimal(simahData.TotalLiablilites, "TotalLiablilites") > 0;
            input.MortgageObligationsAmount = SimahUtilities.SafeConvertToDecimal(simahData.PropertyLoan, "PropertyLoan");
            input.NonMortgageObligationsAmount = SimahUtilities.SafeConvertToDecimal(simahData.PersonalLoan, "PersonalLoan") + 
                SimahUtilities.SafeConvertToDecimal(simahData.AutoleaseLoan, "AutoleaseLoan") + 
                SimahUtilities.SafeConvertToDecimal(simahData.CreditCardLoan, "CreditCardLoan");
            
            // Use CalculatedNetSalary, but fallback to CalculatedGrossSalary if NetSalary is 0 or very small
            decimal netSalary = dakhleResult.CalculatedNetSalary;
            if (netSalary <= 0)
            {
                // Fallback to gross salary if net salary is not available
                decimal grossSalary = dakhleResult.CalculatedGrossSalary;
                input.totalSalary = grossSalary > 0 ? grossSalary : netSalary;
            }
            else
            {
                input.totalSalary = netSalary;
            }
            
            input.minMuqeemSalary = SahlDictionaries.minMuqeemSalary;
            input.minSaudiSalary = SahlDictionaries.minSaudiSalary;
            input.requestedLoanAmount = inquiry.LoanAmount;
            input.hasMortgageSupport = inquiry.HasMortgageSupport;
            input.DOB = Age.ConvertStringToDate_dd_MM_yyyy(inquiry.ClientDateOfBirth);
            return input;
        }

        public static InitialFundingResponseDto CallSahlCalculatorForInitialFunding(InquiryRequest inquiry, Provider provider)
        {
            InitialFundingResponseDto result;
            SahlInputDto input = SahlCalcHelper.CreateSahlInputDtoForInitialFunding(inquiry);
            SahlOutputDto sahloutput = null;
            if (provider.Key == "dashboard1")
            {
                SahlCalc calc = new SahlCalc();
                sahloutput = calc.GetOutput(input);
            }
            //else if (provider.Key == "dashboard2")
            //{
            //    SahlCalc2 calc = new SahlCalc2();
            //    sahloutput = calc.GetOutput(input);
            //}
            //else if (provider.Key == "dashboard3")
            //{
            //    SahlCalc3 calc = new SahlCalc3();
            //    sahloutput = calc.calculate(input, inquiry.JobSector.NameAr);
            //}

            result = SahlCalcHelper.CreateInitialFundingResponseForSahl(input, sahloutput);
            return result;
        }

        public static SahlInputDto CreateSahlInputDtoForInitialFunding(InquiryRequest inquiry)
        {
            SahlInputDto input = new SahlInputDto();
            input.InstallmentMonths = inquiry.FinancePeriod;
            input.jobSector = (JobSectorEnum)inquiry.JobSectorCode;
            input.isSaudi = inquiry.ClientId.StartsWith("1");
            input.hasLoansCommitment = inquiry.Mortgage + inquiry.PersonalFinance > 0;
            input.MortgageObligationsAmount = inquiry.Mortgage;
            input.NonMortgageObligationsAmount = inquiry.PersonalFinance;
            input.totalSalary = inquiry.BasicMonthlySalary;
            input.minMuqeemSalary = SahlDictionaries.minMuqeemSalary;
            input.minSaudiSalary = SahlDictionaries.minSaudiSalary;
            input.requestedLoanAmount = inquiry.LoanAmount;
            input.hasMortgageSupport = inquiry.HasMortgageSupport;
            return input;
        }

        public static InitialFundingResponseDto CreateInitialFundingResponseForSahl(SahlInputDto input, SahlOutputDto sahloutput)
        {
            return new InitialFundingResponseDto
            {
                LoanStartDate = DateTime.Now,
                LoanEndDate = DateTime.Now.AddMonths(input.InstallmentMonths),
                TotalAmountFinancing = Math.Round(sahloutput.AvailableLoanAmount, 2),
                AmountFinancing = Math.Round(sahloutput.AvailableLoanAmount, 2),
                MonthlyPayment = Math.Round(sahloutput.MonthlyPayment, 2),
                MaxLimitOfFinancing = Math.Round(sahloutput.MaxLoanAmount, 2),
                AnnualInterest = Math.Round(sahloutput.AnnualInterest, 2),
                QuotationNo = "1144558899"
            };
        }
    }
}
