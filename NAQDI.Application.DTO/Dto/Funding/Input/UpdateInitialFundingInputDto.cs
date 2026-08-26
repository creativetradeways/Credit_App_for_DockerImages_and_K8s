using Credit.Shared.Attributes;
using System;
using System.ComponentModel.DataAnnotations;

namespace CREDIT.Application.DTO.Dto.Funding.Input
{
    public class UpdateInitialFundingInputDto
    {
        [Required(AllowEmptyStrings = false, ErrorMessage = "Client Id Is Required")]
        [ClientIdValidation]
        public string ClientId { set; get; }


        [Required(ErrorMessage = "ExternalId is required")]
        [ExternalIdValidation]
        public string ExternalId { get; set; }


        [Required(AllowEmptyStrings = false, ErrorMessage = "Basic Monthly Salary Is Required")]
        public decimal BasicMonthlySalary { get; set; }


        [Required(AllowEmptyStrings = false, ErrorMessage = "Loan Amount Is Required")]
        [Range(4999, int.MaxValue, ErrorMessage = "Loan Amount minimum value is 5000") ]
        public decimal LoanAmount { set; get; }

        [Required(AllowEmptyStrings = false, ErrorMessage = "Finance Period Is Required")]
        public int FinancePeriod { set; get; }

        [Required(AllowEmptyStrings = false, ErrorMessage = "Personal Loans ProductType Is Required")]
        public int PersonalLoansProductTypeId { set; get; }

        public int CreditCardsProductTypId { get; set; }
    }
}
