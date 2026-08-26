using System.ComponentModel.DataAnnotations;

namespace CREDIT.Auth.Core.Dto.Authentication.Input
{
    public class UserUpdateInput
    {
        public string Id { get; set; }

        [Required(ErrorMessage = "User Name is required")]
        public string UserName { get; set; }

        [Required(ErrorMessage = "Email is required")]
        public string Email { get; set; }
        public string FullName { get; set; }
        public string PhoneNumber { get; set; }

    }
}
