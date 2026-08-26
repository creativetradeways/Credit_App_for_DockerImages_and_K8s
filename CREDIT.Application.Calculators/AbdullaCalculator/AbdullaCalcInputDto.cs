using CREDIT.Core.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CREDIT.Application.Calculators.AbdullaCalculator
{
    public class AbdullaCalcInputDto
    {
        #region Customer Info

        public ProductTypeEnum ProductType { get; set; }
        public bool isSaudi { get; set; }
        public DateTime DOB { get; set; }
        #endregion

        #region Employer Info

        public JobSectorEnum JobSectorId { get; set; }//input field
        public int? MilitaryJobId { get; set; }//input field
        public DateTime JoinDate { get; set; }//input field
        public decimal BasicWage { get; set; }//input field
        public decimal HousingAllowance { get; set; }//input field
        public decimal TransAllowance { get; set; }//input field
        public decimal OtherAllowance { get; set; }//input field
        public bool HasAdditionalIncome { get; set; }//input field
        public decimal NetAdditionalIncome { get; set; }//input field
        public bool HasMortgageLoan { get; set; }//input field
        public decimal MonthlySupportAmount { get; set; }//input field

        public decimal GrossSalary { get; internal set; }//calculated field
        public decimal GosiDeductions { get; internal set; }//calculated field
        public decimal NetSalary { get; internal set; }//calculated field
        #endregion

        #region Monthly Expenses

        public decimal ExpensesPercentage { get; set; }
        #endregion

        #region Credit History

        public decimal PersonalFinance { get; set; }
        public decimal BuyNowPayLater { get; set; }
        public decimal CarLeasing { get; set; }
        public decimal CreditCard { get; set; }
        public decimal Mortgage { get; set; }
        public decimal MortgageRedf { get; set; }
        #endregion

        #region Offering of required product

        public int TenureInMonths { get; set; }
        public decimal FlatRateYearly { get; set; }
        public decimal Vat { get; set; }

        public decimal LoanAmount { get; set; }
        public bool AcceptMonthlyExpensesAtPolicy { get; set; }

        #endregion
    }
}
