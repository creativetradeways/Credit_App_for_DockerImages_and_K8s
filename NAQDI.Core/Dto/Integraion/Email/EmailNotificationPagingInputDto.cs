using CREDIT.Core.Dto.NQDI;

namespace CREDIT.Core.Dto.Integraion.Email
{
    public class EmailNotificationPagingInputDto : PagingInput
    {
        public string email { get; set; }
        public string memberId { get; set; } 
    }
}
