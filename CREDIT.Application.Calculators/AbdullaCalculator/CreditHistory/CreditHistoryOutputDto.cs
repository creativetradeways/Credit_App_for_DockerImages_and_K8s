using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CREDIT.Application.Calculators.AbdullaCalculator.CreditHistory
{
    public class CreditHistoryOutputDto
    {
        public decimal AmountOfMonthlyExpenses { get; internal set; }
        public decimal CurrentObligationsWithoutMortgage { get; set; }
        public decimal CurrentDbrWithoutMortgage { get; set; }
        public decimal CurrentObligationsWithMortgage { get; internal set; }
        public decimal CurrentDbrWithoutMortgageRatio { get; internal set; }
        public decimal CurrentDbrWithMortgageRatio { get; internal set; }
        public decimal EvaluationDbrOfResponsibleFinance { get; internal set; }
        public decimal MaxAvailableDBR { get; internal set; }
        public decimal EvaluationDBRForRequiredProduct { get; internal set; }
        public decimal DBRCurrentlyWithMonthlyExpensesPercentage { get; internal set; }
        public decimal DBRFinalAvailableDecision { get; internal set; }
        public decimal EvaluationMaxInstallmentOfResponsibleFinance { get; internal set; }
        public decimal MaxAvailableInstallment { get; internal set; }
        public decimal EvaluationMaxInstallmentForRequiredProduct { get; internal set; }
        public decimal DBRCurrentlywithMonthlyExpensesAmount { get; internal set; }
        public decimal InstallmentFinalAvailableDecision { get; internal set; }
    }
}
