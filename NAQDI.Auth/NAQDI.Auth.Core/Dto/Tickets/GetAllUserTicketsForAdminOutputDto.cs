
using System;
using System.ComponentModel.DataAnnotations.Schema;
using CREDIT.Auth.Core.Entities.Identity;
using CREDIT.Auth.Core.Enum;

namespace CREDIT.Auth.Core.Dto.Tickets
{
    public class GetAllUserTicketsForAdminOutputDto
    {
        public long Id { get; set; }
        public string TicketNumber { get; set; }

        public string TktCreateByClientId { get; set; }
        public string TktCreateByName { get; set; }
        public string TktCreateByEmail { get; set; }
        public string TktCreateByPhoneNumber { get; set; }

        public string TicketRequesterClientId { get; set; }
        public string TicketRequesterName { get; set; }
        public string TicketRequesterEmail { get; set; }
        public string TicketRequesterPhoneNumber { get; set; }

        public int TicketTypeId { get; set; }
        public string TicketType { get; set; }            
        public string TicketDetails { get; set; }         
        public DateTime DateSubmitted { get; set; }      
        public string UserDescription { get; set; }     
        public long TicketStatusId { get; set; }
        public string TicketStatus { get; set; }
        public long TicketPriorityId { get; set; }
        public string TicketPriority { get; set; }
        public long TicketSourceId { get; set; }
        public string TicketSource { get; set; }
        public long ProductTypeId { get; set; }
        public string ProductType { get; set; }
        public long AssignedDepartmentId { get; set; }
        public string AssignedDepartment { get; set; }
        public long AssignedManagerId { get; set; }
        public string AssignedManager { get; set; }
        public long AssignedUserId { get; set; }
        public string AssignedUser { get; set; }
        public bool canResolve { get; set; }
        public bool canClose { get; set; }


    }
}
