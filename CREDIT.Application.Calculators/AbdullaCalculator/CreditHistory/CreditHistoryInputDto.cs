using CREDIT.Core.Enum;
using Hangfire.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CREDIT.Application.Calculators.AbdullaCalculator.CreditHistory
{
    public class CreditHistoryInputDto
    {
        public decimal PersonalFinance { get; set; }
        public decimal BuyNowPayLater { get; set; }
        public decimal CarLeasing { get; set; }
        public decimal CreditCard { get; set; }
        public decimal Mortgage { get; set; }
        public decimal MortgageRedf { get; set; }
        public decimal ExpensesPercentage { get; set; }
        public decimal NetSalary { get; internal set; }
        public JobSectorEnum JobSector { get; set; }
        public bool IsSaudi { get; set; }
        public ProductTypeEnum ProductType { get; set; }
    }
}
