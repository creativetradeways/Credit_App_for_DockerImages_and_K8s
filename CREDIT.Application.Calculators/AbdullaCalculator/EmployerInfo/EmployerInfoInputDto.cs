using CREDIT.Core.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CREDIT.Application.Calculators.AbdullaCalculator.EmployerInfo
{
    public class EmployerInfoInputDto
    {
        public bool isSaudi { get; set; }
        public DateTime DOB { get; set; }
        public JobSectorEnum JobSectorId { get; set; }
        public int? MilitaryJobId { get; set; }
        public DateTime JoinDate { get; set; }
        public decimal BasicWage { get; set; }
        public decimal HousingAllowance { get; set; }
        public decimal TransAllowance { get; set; }
        public decimal OtherAllowance { get; set; }
        public bool HasAdditionalIncome { get; set; }
        public decimal NetAdditionalIncome { get; set; }
        public bool HasMortgageLoan { get; set; }
        public decimal MonthlySupportAmount { get; set; }

    }
}
