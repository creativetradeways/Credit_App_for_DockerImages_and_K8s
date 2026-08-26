using System;

namespace CREDIT.Auth.Core.Dto.Authentication.OutPut
{
    public class EndLoginOutput
    {
        public string Token { get; set; }
        //public int Expires { get; set; }
        public string Email { get; set; }
        public string TempPassword { get; set; }
        public DateTime ExpiryDate { get; set; }
        public bool PhoneNumberConfirmed { get; set; }
        //public string UserId { get; set; }
        public string MobileNumber { get; set; }
        public string UserName { get; set; }
        public string ClientDateOfBirth { set; get; }
        public string ClientId { set; get; }
        public bool IsActive { get; set; }
        public string ProviderName { get; set; }
        public string Name { get; set; }
        public int UserTypeId { get; set; }
        public string PINHash { get; set; }
    }


    public class ChangePasswordOutput
    {
        public string UserId { get; set; }
    }

    public class ResetPasswordOutput
    {
        public bool Status { get; set; }
        public string Otp { get; set; }
    }

    public class CompleteResetPasswordOutput : ResetPasswordOutput
    {
    }

    public class RegisterOutput_Old
    {
        public string UserId { get; set; }
        public string MobileNumber { get; set; }

    }
}
