using CREDIT.Integration.Core.Enum;
using CREDIT.Integration.Core.Global;
using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace CREDIT.Integration.Core.Dto.Integeration.MobileVerification.InPut
{
    public class MobileVerificationInPutDTO
    {

        public static MobileVerificationInPutDTO Create(string id, string mobile)
        {
            MobileVerificationInPutDTO obj = new MobileVerificationInPutDTO();

            if (string.IsNullOrEmpty(id) || string.IsNullOrEmpty(mobile))
            {
                throw new AppException(ExceptionEnum.FieldIsRequired);
            }
            var mobildRegex = new Regex(@"^(9665)(5|0|3|6|4|9|1|8|7)([0-9]{7})$");
            if(!mobildRegex.IsMatch(mobile))
            {
                throw new AppException(ExceptionEnum.PhoneNumberNotCorrect);
            }
            obj.id = id;
            obj.mobile = mobile; 
            return obj;
        }


        public string id { get; set; }
        [RegularExpression(@"^(9665)(5|0|3|6|4|9|1|8|7)([0-9]{7})$", ErrorMessage = "not a valid phone number")]
        public string mobile { get; set; }
    }
}
