using System;
using System.ComponentModel.DataAnnotations;

namespace NAQDI.Core.Dto.Funding.Input
{
    public class UpdateInitialFundingInput
    {
        [Required(AllowEmptyStrings = false, ErrorMessage = "Client Id Is Required")]
        [RegularExpression(@"^[1-2]{1}[0-9]{9}$", ErrorMessage = "Client Id not valid")]
        public string ClientId { set; get; }

        [Required(ErrorMessage = "ExternalId is required")]
        public string ExternalId { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = "Baisc Monthly Salary Is Required")]
        public decimal BaiscMonthlySalary { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = "Loan Amount Is Required")]
        [Range(4999, Int32.MaxValue, ErrorMessage = "Loan Amount minimum value is 5000") ]
        public decimal LoanAmount { set; get; }

        [Required(AllowEmptyStrings = false, ErrorMessage = "Finance Period Is Required")]
        public int FinancePeriod { set; get; }

        [Required(AllowEmptyStrings = false, ErrorMessage = "Property Loans ProductType Is Required")]
        public int PropertyLoansProductTypeId { set; get; } 
    }
}
