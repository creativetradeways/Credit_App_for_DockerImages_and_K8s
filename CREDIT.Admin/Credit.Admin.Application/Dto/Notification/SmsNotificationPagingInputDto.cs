
using CREDIT.Core.Dto.NQDI;
using NQDI.DashAdminboard.Core.IDto;

namespace NQDI.Admin.Application.Dto.Notification
{
    public class SmsNotificationPagingInputDto : PagingInput, ISmsNotificationPagingInputDto
    {
        public string phoneNumber { get; set; }
        public string memberId { get; set; }
    }
}
