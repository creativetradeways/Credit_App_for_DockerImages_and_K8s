namespace CREDIT.Integration.Core.Dto.BlackList
{
    public class GetClientStatusOutput
    {
        public bool Blocked { set; get; }
        public long? BlackListServiceRequestId { get; set; }
    }

}
