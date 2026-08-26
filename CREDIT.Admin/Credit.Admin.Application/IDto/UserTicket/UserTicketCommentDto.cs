using NQDI.Admin.Application.Enums;
using System;

namespace NQDI.Admin.Core.IDto.Notification
{
    public class UserTicketCommentDto
    {
        public string CreateUser { get; set; }
        public string CreateUserName { get; set; }
        public string UpdateUser { get; set; }
        public string UpdateUserName { get; set; }
        public DateTime CreateDate { get; set; }
        public DateTime? UpdateDate { get; set; }
        public long Id { get; set; }
        public int TicketId { get; set; }
        public string Comment { get;  set; }
    }
}
