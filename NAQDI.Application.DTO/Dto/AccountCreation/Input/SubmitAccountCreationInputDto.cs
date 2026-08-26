using System.ComponentModel.DataAnnotations;
namespace CREDIT.Application.DTO.Dto.AccountCreation.Input
{
	public class SubmitAccountCreationInputDto
	{
		[Required(AllowEmptyStrings = false, ErrorMessage = "Provider Id Is Required")]
		public int ProviderId { set; get; }
		[Required(AllowEmptyStrings = false, ErrorMessage = "ProductType Id Is Required")]
		public int ProductTypeId { set; get; }
		public string ReferenceID { get; set; }
		[Required(AllowEmptyStrings = false, ErrorMessage = "ClientID Type Code Is Required")]
		public int ClientIDTypeCode { get; set; }
		[Required(AllowEmptyStrings = false, ErrorMessage = "Client Id Is Required")]
		[RegularExpression(@"^[1-2]{1}[0-9]{9}$", ErrorMessage = "Client Id not valid")]
		public string ClientID { get; set; }
		[Required(AllowEmptyStrings = false, ErrorMessage = "Client Birthdate Is Required")]
		[RegularExpression("(0[1-9]|1\\d|2\\d|3[01])\\-(0[1-9]|1[0-2])\\-(13|14|15|16|17|18|19|20)\\d{2}$", ErrorMessage = "Birthdate Format not valid")]
		public string ClientDateOfBirth { get; set; }
		[Required(AllowEmptyStrings = false, ErrorMessage = "Full Name Is Required")]
		public string ClientFullNameEn { get; set; }
		[Required(AllowEmptyStrings = false, ErrorMessage = "Full Name Is Required")]
		public string ClientFullNameAr { get; set; }
		[Required(AllowEmptyStrings = false, ErrorMessage = "Baisc Monthly Salary Is Required")]
		public decimal BaiscMonthlySalary { get; set; }
		[Required(AllowEmptyStrings = false, ErrorMessage = "Allowances  Is Required")]
		public decimal Allowances { get; set; }
		[Required(AllowEmptyStrings = false, ErrorMessage = "Job Sector Is Required")]
		public int JobSectorCode { get; set; }
		public string RequestId { get; set; }

	}
}
