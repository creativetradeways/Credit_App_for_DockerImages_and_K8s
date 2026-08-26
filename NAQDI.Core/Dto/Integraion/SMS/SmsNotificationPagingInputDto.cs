using CREDIT.Core.Dto.NQDI;

namespace CREDIT.Core.Dto.Integraion.SMS
{
    public class SmsNotificationPagingInputDto : PagingInput
    {
        public string phoneNumber { get; set; }
        public string memberId { get; set; }
    }
}
