using System.ComponentModel.DataAnnotations;

namespace CREDIT.Auth.Core.Dto.Authentication.Input
{
	public class EndActivateDashboardAccountInput
	{
		[Required(ErrorMessage = "Email is required")]
		[RegularExpression(@"^[a-zA-Z0-9._%+-]+@(?!gmail\.com$|yahoo\.com$|outlook\.com$|hotmail\.com$)[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$",
		ErrorMessage = "Email must not be from a general email provider (e.g., Gmail, Yahoo, Outlook, Hotmail).")]
		public string Email { get; set; }

        [Required(ErrorMessage = "Password is required")]
        public string OldPassword { get; set; }

        [Required(ErrorMessage = "Password is required")]
		public string NewPassword { get; set; }

        [Required(ErrorMessage = "Password is required")]
        public string NewConfirmedPassword { get; set; }
        public string Otp { get; set; }
    }
}
