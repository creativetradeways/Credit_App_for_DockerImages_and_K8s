using System.ComponentModel.DataAnnotations;

namespace NAQDI.AutoLeasing.Core.Dto.AutoLeasing.Profile.Output
{
    public class GetUserInfoOutput
    {
        public string UserName { get; set; }

        [RegularExpression(@"^(9665)(5|0|3|6|4|9|1|8|7)([0-9]{7})$", ErrorMessage = "not a valid phone number")]
        public string? UserPhone { get; set; }
        [RegularExpression(@"^[a-zA-Z0-9.!#$%&'*+/=?^_`{|}~-]+@[a-zA-Z0-9](?:[a-zA-Z0-9-]{0,61}[a-zA-Z0-9])?(?:\.[a-zA-Z0-9](?:[a-zA-Z0-9-]{0,61}[a-zA-Z0-9])?)*$", ErrorMessage = "Email not valid")]
        public string? UserMail { get; set; }

    }

}
