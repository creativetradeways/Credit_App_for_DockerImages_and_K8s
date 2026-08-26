using System.ComponentModel.DataAnnotations;

namespace NAQDI.AutoLeasing.Core.Dto.AutoLeasing.Inquiry.Input
{
    public class AdditionalDriverInput
    {
        [Required(AllowEmptyStrings = false, ErrorMessage = "Driver Id Is Required")]
        [RegularExpression(@"^[1-2]{1}[0-9]{9}$", ErrorMessage = "Driver Id not valid")]
        public string DriverId { set; get; }

        [Required(AllowEmptyStrings = false, ErrorMessage = "Birthdate Is Required")]

        [RegularExpression("(0?[1-9]|1\\d|2\\d|3[01])\\-(0?[1-9]|1[0-2])\\-(13|14|15|16|17|18|19|20)\\d{2}$", ErrorMessage = "Birthdate Format not valid")]

        public string DateOfBirth { set; get; }

        [Required(AllowEmptyStrings = false, ErrorMessage = "External Id Is Required")]
        public string ExternalId { set; get; }
        [Required(AllowEmptyStrings = false, ErrorMessage = "Permissible Driving Ratio Is Required")]
        public int PermissibleDrivingRatio { set; get; }


    }
}
