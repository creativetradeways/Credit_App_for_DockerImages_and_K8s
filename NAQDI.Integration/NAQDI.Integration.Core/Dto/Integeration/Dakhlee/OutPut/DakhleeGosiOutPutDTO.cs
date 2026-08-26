using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CREDIT.Integration.Core.Dto.Integeration.Dakhlee.OutPut
{
    public class DakhleeGosiOutPutDTO : DakhleeOutput
    {
        public string requestNumber { get; set; }
        public string message { get; set; }
        public List<EmploymentStatusInfo> employmentStatusInfo { get; set; }
    }

    public class EmploymentStatusInfo
    {
        public string fullName { get; set; }
        public decimal basicWage { get; set; }
        public decimal housingAllowance { get; set; }
        public decimal otherAllowance { get; set; }
        public string employerName { get; set; }
        public string workingMonths { get; set; }
        public string employmentStatus { get; set; }
        
        // Gold service fields
        public string dateOfJoining { get; set; }          
        public string salaryStartingDate { get; set; }     
        public string establishmentActivity { get; set; }    
    }
}
