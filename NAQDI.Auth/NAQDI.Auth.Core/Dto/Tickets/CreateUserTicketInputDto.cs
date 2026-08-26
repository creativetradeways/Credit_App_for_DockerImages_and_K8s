

using System;
using Credit.Shared.Attributes;
using CREDIT.Core.Enum;

namespace CREDIT.Auth.Core.Dto.Tickets
{
    public class CreateUserTicketInputDto
    {
        public long Id { get; set; }
        public string TicketNumber { get; set; }          
        public string CustomerName { get; set; }          
        public string ClientId { get; set; }              
        public string MobileNumber { get; set; }          
        public string Email { get; set; }                 
        public int TicketTypeId { get; set; }
        public int TicketType { get; set; }            
        public string TicketDetails { get; set; }         
        public DateTime DateSubmitted { get; set; }       
        public string UserDescription { get; set; }      
        public int TicketStatusId { get; set; }
        public string TicketStatus { get; set; }
        public int TicketPriorityId { get; set; }
        public string TicketPriority { get; set; }
        public int TicketSourceId { get; set; }
        public string TicketSource { get; set; }
        public int ProductTypeId { get; set; }
        public string ProductType { get; set; }
        public int AssignedDepartmentId { get; set; }
        public string AssignedDepartment { get; set; }
        public string AssignedManagerId { get; set; }
        public string AssignedManager { get; set; }
        public string AssignedUserId { get; set; }
        public string AssignedUser { get; set; }

        public string TicketRequesterIqama { get; set; }
        public string TicketRequesterName { get; set; }
        public string TicketRequesterEmail { get; set; }
        public string TicketRequesterContact { get; set; }

    }
}
