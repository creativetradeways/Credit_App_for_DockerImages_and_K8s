namespace CREDIT.Auth.Core.Dto.Authentication.OutPut
{
    public class ActivateEmailOutput
    {
        public bool Success { set; get; }
        public string Key { get; set; }
    }
    public class ResendActivateEmailOutput : ActivateEmailOutput
    {
    }
}
