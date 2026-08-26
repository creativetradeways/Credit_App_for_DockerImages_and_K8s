using System.ComponentModel.DataAnnotations;
namespace NQDI.Admin.Application.Dto.Auth
{
	public class ForgetPasswordDto
	{
		[Required]
		public string UserId { get; set; }
		[Required]
		public string Token { get; set; }
		[Required]
		public string Password { get; set; }
	}
}
