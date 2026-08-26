namespace NQDI.Admin.Core.IDto
{
    public interface IEmailNotificationPagingInputDto : IPagingInputDto
    {
        public string email { get; set; }
        public string memberId { get; set; } 
    }
}
