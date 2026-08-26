using CREDIT.Auth.Core.Entities.Identity;
using CREDIT.Auth.Core.Enum;
using CREDIT.Auth.Core.Global;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime;
using System.Text.RegularExpressions;
using static System.Net.WebRequestMethods;

namespace CREDIT.Auth.Core.Entities.User
{
    [Table("UserOTP")]
    public class UserOTP
    {
        public static UserOTP CreateCreditUserOTP(string MethodName, string ClientId, string Mobile, string Email, string OTP, 
            int OtpExpiryDateMinutes, string referenceId = null)
        {            

            if (string.IsNullOrEmpty(MethodName )||
                string.IsNullOrEmpty(OTP )||
                string.IsNullOrEmpty(ClientId )||
                string.IsNullOrEmpty(Mobile )||
                string.IsNullOrEmpty(Email ))
            {
                throw new AppException(AuthExceptionEnum.FieldIsRequired);
            }
            var emailRegx = new Regex( @"[a-z0-9!#$%&'*+/=?^_`{|}~-]+(?:\.[a-z0-9!#$%&'*+/=?^_`{|}~-]+)*@(?:[a-z0-9](?:[a-z0-9-]*[a-z0-9])?\.)+[a-z0-9](?:[a-z0-9-]*[a-z0-9])?");
            if (!emailRegx.Match(Email).Success)
            {
                throw new AppException(AuthExceptionEnum.EmailFormatNotValid);
            }
            var phoneRegx = new Regex(@"^(9665)(5|0|3|6|4|9|1|8|7)([0-9]{7})$");
            if (!phoneRegx.Match(Mobile).Success)
            {
                throw new AppException(AuthExceptionEnum.PhoneNumberNotCorrect);
            }
            if (OTP.Length != 4)
            {
                throw new AppException(AuthExceptionEnum.OtpFormatNotValid);
            }
            UserOTP userOTP = new UserOTP();
            userOTP.MethodName = MethodName;
            userOTP.ClientId = ClientId;
            userOTP.Mobile = Mobile;
            userOTP.Email = Email;
            userOTP.OTP = OTP;
            userOTP.ExpiryDate = DateTime.Now.AddMinutes(OtpExpiryDateMinutes);
            userOTP.UserTypeId = (int)UserTypeEnum.CreditUser;

            if (!string.IsNullOrEmpty(referenceId))
                userOTP.ReferenceId = referenceId;

            userOTP.IsVerified = false;
            userOTP.CreatedDate = DateTime.Now;

            return userOTP;
        }

        public static UserOTP CreateDashboardUserOTP(
            string MethodName, 
            string Mobile, 
            string Email, 
            string OTP,
            int UserTypeId,
            int OtpExpiryDateMinutes, 
            string referenceId = null)
        {            

            if (string.IsNullOrEmpty(MethodName) ||
                string.IsNullOrEmpty(OTP) ||                
                string.IsNullOrEmpty(Mobile) ||
                string.IsNullOrEmpty(Email))
            {
                throw new AppException(AuthExceptionEnum.FieldIsRequired);
            }
            var emailRegx = new Regex(@"[a-z0-9!#$%&'*+/=?^_`{|}~-]+(?:\.[a-z0-9!#$%&'*+/=?^_`{|}~-]+)*@(?:[a-z0-9](?:[a-z0-9-]*[a-z0-9])?\.)+[a-z0-9](?:[a-z0-9-]*[a-z0-9])?");
            if (!emailRegx.Match(Email).Success)            
                throw new AppException(AuthExceptionEnum.EmailFormatNotValid);
            
            var phoneRegx = new Regex(@"^(9665)(5|0|3|6|4|9|1|8|7)([0-9]{7})$");
            if (!phoneRegx.Match(Mobile).Success)            
                throw new AppException(AuthExceptionEnum.PhoneNumberNotCorrect);
            
            if (OTP.Length != 4)            
                throw new AppException(AuthExceptionEnum.OtpFormatNotValid);
            
            UserOTP userOTP = new UserOTP();
            userOTP.MethodName = MethodName;            
            userOTP.Mobile = Mobile;
            userOTP.Email = Email;
            userOTP.OTP = OTP;
            userOTP.ExpiryDate = DateTime.Now.AddMinutes(OtpExpiryDateMinutes);
            userOTP.UserTypeId = UserTypeId;

            if (!string.IsNullOrEmpty(referenceId))
                userOTP.ReferenceId = referenceId;

            userOTP.IsVerified = false;
            userOTP.CreatedDate = DateTime.Now;

            return userOTP;
        }

        public static UserOTP CreateAdminUserOTP(
         string MethodName,
         string Mobile,
         string Email,
         string OTP,
         int OtpExpiryDateMinutes)
        {            

            if (string.IsNullOrEmpty(MethodName) ||
                string.IsNullOrEmpty(OTP) ||
                string.IsNullOrEmpty(Mobile) ||
                string.IsNullOrEmpty(Email))
            {
                throw new AppException(AuthExceptionEnum.FieldIsRequired);
            }

            var emailRegx = new Regex(@"[a-z0-9!#$%&'*+/=?^_`{|}~-]+(?:\.[a-z0-9!#$%&'*+/=?^_`{|}~-]+)*@(?:[a-z0-9](?:[a-z0-9-]*[a-z0-9])?\.)+[a-z0-9](?:[a-z0-9-]*[a-z0-9])?");
            if (!emailRegx.Match(Email).Success)
                throw new AppException(AuthExceptionEnum.EmailFormatNotValid);

            var phoneRegx = new Regex(@"^(9665)(5|0|3|6|4|9|1|8|7)([0-9]{7})$");
            if (!phoneRegx.Match(Mobile).Success)
                throw new AppException(AuthExceptionEnum.PhoneNumberNotCorrect);

            if (OTP.Length != 4)
                throw new AppException(AuthExceptionEnum.OtpFormatNotValid);

            UserOTP userOTP = new UserOTP();
            userOTP.MethodName = MethodName;
            userOTP.Mobile = Mobile;
            userOTP.Email = Email;
            userOTP.OTP = OTP;
            userOTP.ExpiryDate = DateTime.Now.AddMinutes(OtpExpiryDateMinutes);
            userOTP.UserTypeId = (int) UserTypeEnum.CreditAdminUser;

            userOTP.IsVerified = false;
            userOTP.CreatedDate = DateTime.Now;

            return userOTP;
        }
		public void Expire()
		{
			ExpiryDate = DateTime.UtcNow;
		}

		[Key]
        public int Id { get; set; }
        public DateTime? CreatedDate { get; private set; } = DateTime.Now;
        [MaxLength(450)]
        public string? CreatedBy { get; private set; }
        public DateTime? ModifiedDate { get; private set; } = DateTime.Now;
        [MaxLength(450)]
        public string ModifiedBy { get; private set; }
        [StringLength(50)]
        public string OTP { get; private set; }
        [StringLength(250)]
        public string Email { get; private set; }
        [StringLength(50)]
        public string ClientId { get; private set; }
        [StringLength(50)]
        public string Mobile { get; private set; }
        public DateTime? ExpiryDate { get; private set; }
        public bool? IsVerified { get; set; }
        [StringLength(50)]
        public string MethodName { get;  private set; }

        [StringLength(15)]
        public string ReferenceId { get; private set; }

        public int UserTypeId { get; set; }
        public virtual UserType UserType { get; set; }
        public int AttemptCount { get; set; }
        public bool IsLocked { get; set; }
		public DateTime? LockedAt { get; set; }

	}
}
