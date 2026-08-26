namespace CREDIT.Auth.Core.Dto.Authentication.OutPut
{
    public class BeginRegisterOutput
    {
        public bool Success { set; get; }
        public string OTP { get; set; }
        public string Key { get; set; }

    }

    public class ResendOTPOutput : BeginRegisterOutput
    { }
}
