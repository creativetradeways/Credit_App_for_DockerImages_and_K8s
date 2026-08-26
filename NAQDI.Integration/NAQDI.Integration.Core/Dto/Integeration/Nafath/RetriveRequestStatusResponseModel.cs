namespace CREDIT.Integration.Core.Dto.Integeration.Nafath
{
    public class RetriveRequestStatusResponseModel
    {
        public string Status { set; get; }
        public string UserId { set; get; }
        public string ClientId { set; get; }

    }

    public enum Status
    {
        WAITING,
        EXPIRED,
        REJECTED,
        COMPLETED
    }
}
