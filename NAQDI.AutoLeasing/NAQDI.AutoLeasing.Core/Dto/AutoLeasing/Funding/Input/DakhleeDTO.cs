using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NAQDI.AutoLeasing.Core.Dto.AutoLeasing.Funding.Input
{
    public class ClientSalary
    {
        public string FullName { set; get; }
        public decimal? BasicWage { get; set; }
        public decimal? HousingAllowance { get; set; }
        public decimal? OtherAllowance { get; set; }
        public string EmployerName { get; set; }
        public string WorkingMonths { get; set; }
        public string EmploymentStatus { get; set; }
        //government section
        public string EmployeeNameAr { get; set; }
        public string EmployeeNameEn { get; set; }
        public string AgencyCode { get; set; }
        public string AgencyName { get; set; }
        public string AccountNumber { get; set; }
        public string BankCode { get; set; }
        public string BankName { get; set; }
        public string EmployeeJobNumber { get; set; }
        public string EmployeeJobTitle { get; set; }
        public string AgencyEmploymentDate { get; set; }
        public string PayMonth { get; set; }
        public string BasicSalary { get; set; }
        public string TotalAllownces { get; set; }
        public string TotalDeductions { get; set; }
        public string NetSalary { get; set; }
    }
}
