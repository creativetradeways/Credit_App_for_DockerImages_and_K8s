using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CREDIT.Integration.Core.Dto.Integeration.Dakhlee.OutPut
{
    public class DakhleeGovernmentOutPutDTO : DakhleeOutput
    {
        public List<Datum> data { get; set; }
        public string requestNumber { get; set; }
        //public string message { get; set; }
    }

    public class Datum
    {
        public PersonalInfo personalInfo { get; set; }
        public EmployerInfo employerInfo { get; set; }
        public BankInfo bankInfo { get; set; }
        public EmploymentInfo employmentInfo { get; set; }
        public PayslipInfo payslipInfo { get; set; }
    }

    public class PersonalInfo
    {
        public string employeeNameAr { get; set; }
        public string? employeeNameEn { get; set; }
    }

    public class EmployerInfo
    {
        public string agencyCode { get; set; }
        public string agencyName { get; set; }
    }

    public class BankInfo
    {
        public string accountNumber { get; set; }
        public string bankCode { get; set; }
        public string bankName { get; set; }
    }

    public class EmploymentInfo
    {
        public string employeeJobNumber { get; set; }
        public string employeeJobTitle { get; set; }
        public string agencyEmploymentDate { get; set; }
    }

    public class PayslipInfo
    {
        public string payMonth { get; set; }
        public decimal basicSalary { get; set; }
        public decimal totalAllownces { get; set; }
        public decimal totalDeductions { get; set; }
        public decimal netSalary { get; set; }
    }
}
