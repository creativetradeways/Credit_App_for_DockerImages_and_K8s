
using CREDIT.Core.Dto.NQDI;
using NQDI.Admin.Core.IDto;

namespace NQDI.Admin.Application.Dto.Notification
{
    public class EmailNotificationPagingInputDto : PagingInput, IEmailNotificationPagingInputDto
    {
        public string email { get; set; }
        public string memberId { get; set; }
    }
}
