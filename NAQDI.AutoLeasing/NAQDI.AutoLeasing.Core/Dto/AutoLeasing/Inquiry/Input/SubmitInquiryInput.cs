using System;
using System.ComponentModel.DataAnnotations;

namespace NAQDI.AutoLeasing.Core.Dto.AutoLeasing.Inquiry.Input
{
    public class SubmitInquiryInput
    {

        [Required(AllowEmptyStrings = false, ErrorMessage = "ProductType Id Is Required")]
        public int ProductTypeId { set; get; }

        [Required(AllowEmptyStrings = false, ErrorMessage = "Client Id Is Required")]
        [RegularExpression(@"^[1-2]{1}[0-9]{9}$", ErrorMessage = "Client Id not valid")]
        public string ClientId { set; get; }

        [Required(AllowEmptyStrings = false, ErrorMessage = "Client Birthdate Is Required")]

        [RegularExpression("(0?[1-9]|1\\d|2\\d|3[01])\\-(0?[1-9]|1[0-2])\\-(13|14|15|16|17|18|19|20)\\d{2}$", ErrorMessage = "Birthdate Format not valid")]
        public string ClientDateOfBirth { set; get; }
      
        [Required(AllowEmptyStrings = false, ErrorMessage = "Baisc Monthly Salary Is Required")]
        public decimal BaiscMonthlySalary { get; set; }
        [Required(AllowEmptyStrings = false, ErrorMessage = "Allowances  Is Required")]
        public decimal Allowances { get; set; }
        [Required(AllowEmptyStrings = false, ErrorMessage = "Total current loans deduction Is Required")]
        public decimal Totalcurrentloansdeduction { get; set; }
        [Required(AllowEmptyStrings = false, ErrorMessage = "Other Expenses Is Required")]
        public decimal OtherExpenses { set; get; }
        [Required(AllowEmptyStrings = false, ErrorMessage = "Job Sector Is Required")]
        public int JobSectorCode { get; set; }
        [Required(AllowEmptyStrings = false, ErrorMessage = "Dwelling Type Is Required")]
        public string TypeOfDwellingCode { get; set; }

               
        public int VehicleModelYear { get; set; }        
        public int VehicleMakerId { get; set; }        
        public int VehicleModelId { get; set; }        
        public int VehicleValue { get; set; }
        public string QuotationPdf { get; set; }
        public string StructureNo { get; set; }
        public int FinancePeriod { get; set; }
		[Required(AllowEmptyStrings = false, ErrorMessage = "Disclaimer Is Required")]
		public bool Disclaimer { get; set; }


	}

}
