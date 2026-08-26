using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CREDIT.Application.Calculators.SahlCalculator
{
    public class SahlOutputDto
    {
        public decimal AvailableLoanAmount { get; set; }  // D19 //مبلغ التمويل المتاح
        public decimal MonthlyPayment { get; set; }  // D20 //القسط الشهري 
        public decimal InterestAmount { get; set; }  // D21 //اجمالي الارباح
        public decimal TotalLoanAmount { get; set; }  // D22 //اجمالي التمويل
        public decimal MaxLoanAmount { get; set; } // اقصى تمويل مسمح للفرد
        public decimal AnnualInterest { get; internal set; }
    }
}
