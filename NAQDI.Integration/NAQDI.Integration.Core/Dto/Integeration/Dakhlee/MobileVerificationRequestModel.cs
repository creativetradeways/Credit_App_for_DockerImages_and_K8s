namespace CREDIT.Integration.Core.Dto.Integeration.Dakhlee
{
    public class MobileVerificationRequestModel
    {
        public string ClientId { get; set; }
        public string PhoneNumber { set; get; }
        public int ElmDataNumberOfDaysToInvalidate { get; set; }
    }
}
