using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CREDIT.Application.Calculators.AbdullaCalculator.EmployerInfo
{
    public class EmployerInfoOutputDto
    {
        public decimal NetSalary { get; set; }
        public decimal AgeInYear { get; internal set; }
        public decimal Deductions { get; internal set; }
        public int ServiceDaysLength { get; internal set; }
        public decimal GrossSalary { get; internal set; }
    }
}
