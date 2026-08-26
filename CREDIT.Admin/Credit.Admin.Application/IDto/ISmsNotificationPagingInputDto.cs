using NQDI.Admin.Core.IDto;

namespace NQDI.DashAdminboard.Core.IDto
{
    public interface ISmsNotificationPagingInputDto : IPagingInputDto
    {
        public string phoneNumber { get; set; }
        public string memberId { get; set; }
    }
}
