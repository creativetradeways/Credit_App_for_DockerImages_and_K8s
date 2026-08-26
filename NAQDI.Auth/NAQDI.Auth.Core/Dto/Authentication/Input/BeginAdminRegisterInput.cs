using System.ComponentModel.DataAnnotations;

namespace CREDIT.Auth.Core.Dto.Authentication.Input
{
	public class BeginAdminRegisterInput
	{
		[Required(ErrorMessage = "Email is required")]
		[RegularExpression(@"^[a-zA-Z0-9._%+-]+@(?!gmail\.com$|yahoo\.com$|outlook\.com$|hotmail\.com$)[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$",
		ErrorMessage = "Email must not be from a general email provider (e.g., Gmail, Yahoo, Outlook, Hotmail).")]
		public string CompanyEmail { get; set; }

		[Required(AllowEmptyStrings = false, ErrorMessage = "Phone Number Is Required")]
		[RegularExpression(@"^(9665)(5|0|3|6|4|9|1|8|7)([0-9]{7})$", ErrorMessage = "Phone number is not valid")]
		public string PhoneNumber { get; set; }

		[Required(ErrorMessage = "Name is required")]
		public string Name { get; set; }

        [Required(ErrorMessage = "Provider is required")]
        public int ProviderId { get; set; }
        public string ProductId { get; set; }
    }
}
