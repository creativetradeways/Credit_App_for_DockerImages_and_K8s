using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using CREDIT.Integration.Core.Entities.Base;

namespace CREDIT.Integration.Core.Entities.Integeration.Dakhlee
{
    [Table(nameof(DakhleeClient), Schema = "Intg")]
    public class DakhleeClient : FullAuditEntity
    {

        [StringLength(10)]
        public string ClientId { set; get; }
        public bool IsGoverment { get; set; }
        public bool IsExpired { set; get; }
        //other section
        [StringLength(100)]
        public string FullName { set; get; }

        #region Gov
        public string PayMonth { get; set; } = "0";
        public string BasicSalary { get; set; } = "0";
        public string NetSalary { get; set; } = "0";
        public string TotalDeductions { get; set; } = "0";
        public string TotalAllownces { get; set; } = "0";
        public string AgencyEmploymentDate { get; set; }
        #endregion

        #region GOSI
        public string? BasicWage { get; set; } = "0";
        public string? HousingAllowance { get; set; } = "0";
        public string? OtherAllowance { get; set; } = "0";
        public string? WorkingMonths { get; set; } = "0";
        public bool? IsActive { get; set; } = false;
        public string EmployerName { get; set; }
        
        // Gold service fields (encrypted)
        public string? DateOfJoining { get; set; }             
        public string? SalaryStartingDate { get; set; }         
        public string? EstablishmentActivity { get; set; }       
        #endregion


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
    }
}
