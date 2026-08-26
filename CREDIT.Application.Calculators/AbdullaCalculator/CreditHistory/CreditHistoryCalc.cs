using CREDIT.Core.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CREDIT.Application.Calculators.AbdullaCalculator.CreditHistory
{
    public class CreditHistoryCalc
    {
        public CreditHistoryOutputDto CalculateCreditHistory(CreditHistoryInputDto input)
        {
            CreditHistoryOutputDto output = new CreditHistoryOutputDto();
            output.AmountOfMonthlyExpenses = GetAmountOfMonthlyExpenses(input, output);
            output.CurrentObligationsWithoutMortgage = GetCurrentObligationsWithoutMortgage(input, output);
            output.CurrentObligationsWithMortgage = GetCurrentObligationsWithMortgage(input, output);
            output.CurrentDbrWithoutMortgageRatio = GetCurrentDbrWithoutMortgageRatio(input, output);
            output.CurrentDbrWithMortgageRatio = GetCurrentDbrWithMortgageRatio(input, output);
            output.EvaluationDbrOfResponsibleFinance = GetEvaluationDbrOfResponsibleFinance(
                input.IsSaudi, input.NetSalary, input.JobSector, input.PersonalFinance, 
                input.BuyNowPayLater, input.CarLeasing, input.CreditCard, input.Mortgage, input.MortgageRedf);
            output.MaxAvailableDBR = GetMaxAvailableDBR(output.EvaluationDbrOfResponsibleFinance, output.CurrentDbrWithoutMortgageRatio, output.CurrentDbrWithMortgageRatio);
            output.EvaluationDBRForRequiredProduct = GetEvaluationDBRForRequiredProduct(input.ProductType, input.NetSalary, output.CurrentDbrWithoutMortgage,
            output.CurrentDbrWithMortgageRatio, output.MaxAvailableDBR);
            output.DBRCurrentlyWithMonthlyExpensesPercentage = GetDBRCurrentlyWithMonthlyExpensesPercentage(output.EvaluationDbrOfResponsibleFinance, input.ExpensesPercentage);
            output.DBRFinalAvailableDecision = GetDBRFinalAvailableDecision(output.DBRCurrentlyWithMonthlyExpensesPercentage, output.EvaluationDBRForRequiredProduct, output.MaxAvailableDBR);

            output.EvaluationMaxInstallmentOfResponsibleFinance = GetEvaluationMaxInstallmentOfResponsibleFinance(output.EvaluationDbrOfResponsibleFinance, input.NetSalary);
            output.MaxAvailableInstallment = GetMaxAvailableInstallment(output.MaxAvailableDBR, input.NetSalary);
            output.EvaluationMaxInstallmentForRequiredProduct = GetEvaluationMaxInstallmentForRequiredProduct(output.EvaluationDBRForRequiredProduct, input.NetSalary);
            output.DBRCurrentlywithMonthlyExpensesAmount = GetDBRCurrentlywithMonthlyExpensesAmount(output.DBRCurrentlyWithMonthlyExpensesPercentage, input.NetSalary);
            output.InstallmentFinalAvailableDecision = GetInstallmentFinalAvailableDecision(output.DBRFinalAvailableDecision, input.NetSalary);
            return output;
        }

        private decimal GetInstallmentFinalAvailableDecision(decimal dBRFinalAvailableDecision, decimal netSalary)
        {
            return dBRFinalAvailableDecision * netSalary;
        }

        private decimal GetDBRCurrentlywithMonthlyExpensesAmount(decimal dBRCurrentlyWithMonthlyExpensesPercentage, decimal netSalary)
        {
            return dBRCurrentlyWithMonthlyExpensesPercentage * netSalary;
        }

        private decimal GetEvaluationMaxInstallmentForRequiredProduct(decimal evaluationDBRForRequiredProduct, decimal netSalary)
        {
            return evaluationDBRForRequiredProduct * netSalary;
        }

        private decimal GetMaxAvailableInstallment(decimal maxAvailableDBR, decimal netSalary)
        {
            return maxAvailableDBR * netSalary;
        }

        private decimal GetEvaluationMaxInstallmentOfResponsibleFinance(decimal evaluationDbrOfResponsibleFinance, decimal netSalary)
        {
            return evaluationDbrOfResponsibleFinance * netSalary;
        }

        private decimal GetDBRFinalAvailableDecision(
            decimal dBRCurrentlyWithMonthlyExpensesPercentage, 
            decimal evaluationDBRForRequiredProduct,
            decimal maxAvailableDBR)
        {
            if (dBRCurrentlyWithMonthlyExpensesPercentage > 1)
            {
                return (1 - dBRCurrentlyWithMonthlyExpensesPercentage) + evaluationDBRForRequiredProduct ;
            }
            else
                return maxAvailableDBR;
                
        }

        private decimal GetDBRCurrentlyWithMonthlyExpensesPercentage(decimal EvaluationDbrOfResponsibleFinance, decimal expensesPercentage)
        {
            return EvaluationDbrOfResponsibleFinance + expensesPercentage;
        }

        decimal GetEvaluationDBRForRequiredProduct(ProductTypeEnum requiredProduct, decimal netSalary, decimal currentDbrWithoutMortgage,
            decimal currentDbrWithMortgage, decimal maxAvailableDbr)
        {
            // Determine the evaluation DBR based on the required product
            decimal evaluationDbr = requiredProduct switch
            {
                ProductTypeEnum.PersonalLoan => 0.3333m, // 33.33%
                //"Buy Now Pay Later" => 0.3333m, // 33.33%
                ProductTypeEnum.AutoLeasing => 0.3333m, // 33.33%
                ProductTypeEnum.CreditCard => 0.3333m, // 33.33%                
                _ when requiredProduct == ProductTypeEnum.PropertyLoan || netSalary < 15000 => 0.55m, // 55%
               //ffk changes
                // _ => 0m
                _ => 0.333m
            };

            decimal maxCurrentDbr = Math.Max(currentDbrWithoutMortgage, currentDbrWithMortgage);
            decimal difference = evaluationDbr - maxCurrentDbr;
            return difference < 0 ? maxAvailableDbr : difference;
        }

        decimal GetMaxAvailableDBR(decimal evaluationDbrOfResponsibleFinance, decimal currentDbrWithoutMortgage, decimal currentDbrWithMortgage)
        {            
            decimal maxCurrentDbr = Math.Max(currentDbrWithoutMortgage, currentDbrWithMortgage);            
            decimal difference = evaluationDbrOfResponsibleFinance - maxCurrentDbr;
            return difference < 0 ? 0 : difference;
        }


        decimal GetEvaluationDbrOfResponsibleFinance(
            bool IsSaudi, decimal netSalary, JobSectorEnum jobSector,
            decimal personalFinance, decimal buyNowPayLater, decimal carLeasing,
            decimal creditCardsFullLimits, decimal mortgage, decimal mortgageREDFOrMOH)
        {            
            bool HasNoLiabilities() =>
                personalFinance == 0 && buyNowPayLater == 0 && carLeasing == 0 &&
                creditCardsFullLimits == 0 && mortgage == 0 && mortgageREDFOrMOH == 0;
            
            bool HasLiabilities() =>
                personalFinance > 0 || buyNowPayLater > 0 || carLeasing > 0 || creditCardsFullLimits > 0;
            
            bool IsMilitaryOrPrivateOrGov() =>
                jobSector == JobSectorEnum.Military || 
                jobSector == JobSectorEnum.Private || 
                jobSector == JobSectorEnum.QuasiGovernmental ||
                jobSector == JobSectorEnum.Government;


            bool IsRetired() => jobSector == JobSectorEnum.Retired;

            // Logic for netSalary < 15000
            if (netSalary < 15000)
            {
                if (IsMilitaryOrPrivateOrGov() && HasNoLiabilities())
                    return 0.3333m; // 33.33%

                if (IsRetired() && HasNoLiabilities())
                    return 0.25m; // 25%

                if (IsMilitaryOrPrivateOrGov() && HasLiabilities() && mortgage == 0 && mortgageREDFOrMOH == 0)
                    return 0.45m; // 45%

                if (IsRetired() && HasLiabilities() && mortgage == 0 && mortgageREDFOrMOH == 0)
                    return 0.45m; // 45%

                if (IsMilitaryOrPrivateOrGov() && HasLiabilities() && mortgage > 0 && mortgageREDFOrMOH == 0)
                    return 0.55m; // 55%

                if (IsRetired() && HasLiabilities() && mortgage > 0 && mortgageREDFOrMOH == 0)
                    return 0.45m; // 45%

                if (IsMilitaryOrPrivateOrGov() && HasLiabilities() && mortgageREDFOrMOH > 0)
                    return 0.65m; // 65%

                if (IsRetired() && HasLiabilities() && mortgageREDFOrMOH > 0)
                    return 0.65m; // 65%
            }

            // Logic for netSalary >= 15000 and <= 24999.99
            if (netSalary >= 15000 && netSalary <= 24999.99m)
            {
                if (IsMilitaryOrPrivateOrGov() && HasNoLiabilities())
                    return 0.3333m; // 33.33%

                if (IsRetired() && HasNoLiabilities())
                    return 0.25m; // 25%

                if (IsMilitaryOrPrivateOrGov() && HasLiabilities() && mortgage == 0 && mortgageREDFOrMOH == 0)
                    return 0.45m; // 45%

                if (IsRetired() && HasLiabilities() && mortgage == 0 && mortgageREDFOrMOH == 0)
                    return 0.45m; // 45%

                if (IsMilitaryOrPrivateOrGov() && mortgage > 0 && mortgageREDFOrMOH == 0)
                    return 0.65m; // 65%

                if (IsRetired() && mortgage > 0 && mortgageREDFOrMOH == 0)
                    return 0.65m; // 65%

                if (IsMilitaryOrPrivateOrGov() && HasLiabilities() && mortgageREDFOrMOH > 0)
                    return 0.65m; // 65%

                if (IsRetired() && HasLiabilities() && mortgageREDFOrMOH > 0)
                    return 0.65m; // 65%
            }

            // Logic for netSalary >= 25000
            if (netSalary >= 25000)
            {
                if (IsMilitaryOrPrivateOrGov() && HasNoLiabilities())
                    return 0.3333m; // 33.33%

                if (IsRetired() && HasNoLiabilities())
                    return 0.25m; // 25%

                if (IsMilitaryOrPrivateOrGov() && HasLiabilities() && mortgage == 0 && mortgageREDFOrMOH == 0)
                    return 0.60m; // 60%

                if (IsRetired() && HasLiabilities() && mortgage == 0 && mortgageREDFOrMOH == 0)
                    return 0.45m; // 45%

                if (IsMilitaryOrPrivateOrGov() && mortgage > 0 && mortgageREDFOrMOH == 0)
                    return 0.70m; // 70%

                if (IsRetired() && HasLiabilities() && mortgage > 0 && mortgageREDFOrMOH == 0)
                    return 0.65m; // 65%

                if (IsMilitaryOrPrivateOrGov() && HasLiabilities() && mortgageREDFOrMOH > 0)
                    return 0.70m; // 70%

                if (IsRetired() && HasLiabilities() && mortgageREDFOrMOH > 0)
                    return 0.65m; // 65%
            }

            // Default value if no conditions match
            //ffk changes 
           //return 0m;
            return 0.333m;
        }


        private static decimal GetCurrentDbrWithMortgageRatio(CreditHistoryInputDto input, CreditHistoryOutputDto output)
        {
            return output.CurrentObligationsWithMortgage / input.NetSalary;
        }

        private static decimal GetCurrentDbrWithoutMortgageRatio(CreditHistoryInputDto input, CreditHistoryOutputDto output)
        {
            return output.CurrentObligationsWithoutMortgage / input.NetSalary;
        }

        private static decimal GetCurrentObligationsWithMortgage(CreditHistoryInputDto input, CreditHistoryOutputDto output)
        {
            return output.CurrentObligationsWithoutMortgage +
                            input.Mortgage + input.MortgageRedf;
        }

        private static decimal GetCurrentObligationsWithoutMortgage(CreditHistoryInputDto input, CreditHistoryOutputDto output)
        {
            return input.PersonalFinance + input.BuyNowPayLater + input.CarLeasing +
                            (input.CreditCard * abdullaDictionaries.CreditCardRatio);
        }

        private static decimal GetAmountOfMonthlyExpenses(CreditHistoryInputDto input, CreditHistoryOutputDto output)
        {
            return input.ExpensesPercentage * input.NetSalary;
        }

        private decimal GetDbrWithoutMortgage(CreditHistoryInputDto input)
        {
            throw new NotImplementedException();
        }
    }
}
