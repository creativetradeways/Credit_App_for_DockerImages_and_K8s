using Credit.Shared.Attributes;
using System.ComponentModel.DataAnnotations;

namespace CREDIT.Application.DTO.Dto.Inquiry.Input
{
    public class AdditionalDriverInputDto
    {
        [Required(AllowEmptyStrings = false, ErrorMessage = "Driver Id Is Required")]
        [RegularExpression(@"^[1-2]{1}[0-9]{9}$", ErrorMessage = "Driver Id not valid")]
        public string DriverId { set; get; }


        [Required(AllowEmptyStrings = false, ErrorMessage = "Birthdate Is Required")]
        [DateOfBirthValidation]
        public string DateOfBirth { set; get; }
        public bool isHijriDateOfBirth { get; set; } = false;


        [Required(AllowEmptyStrings = false, ErrorMessage = "External Id Is Required")]        
        [ExternalIdValidation]
        public string ExternalId { set; get; }


        [Required(AllowEmptyStrings = false, ErrorMessage = "Permissible Driving Ratio Is Required")]
        public int PermissibleDrivingRatio { set; get; }


    }
}
