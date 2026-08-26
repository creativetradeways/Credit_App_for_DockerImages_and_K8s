
using CREDIT.Auth.Core.Enum;

namespace CREDIT.Auth.Core.Dto.Tickets
{
    public class GetAllUserTicketsOutputDto
    {
        public int Id { get; set; }
        public TicketStatusEnum Status { get; set; }
        public string UserDescription { get; set; }
        public string LoanNo { get; set; }
        public string Details { get; set; }
    }
}
