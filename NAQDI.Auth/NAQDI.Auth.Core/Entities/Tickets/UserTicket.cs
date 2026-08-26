
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using CREDIT.Auth.Core.Entities.Base;
using CREDIT.Auth.Core.Entities.Departments;
using CREDIT.Auth.Core.Entities.Identity;
using CREDIT.Auth.Core.Enum;


namespace CREDIT.Auth.Core.Entities.Tickets
{
    public class UserTicket : AuditEntity
    {
        [Key]
        public int Id { get; set; }
        public string UserDescription { get; set; }
        public string LoanNo { get; set; }
        public string Details { get; set; }
        public string TicketNumber { get; set; }
        public int? TicketTypeId { get; set; }

        [ForeignKey(nameof(TicketTypeId))]
        public virtual TicketType TicketType { get; set; }

        [ForeignKey(nameof(CreateUser))]
        public virtual ApplicationUser<string> TktCreateByUser { get; set; }

        public int? TicketSourceId { get; set; }

        [ForeignKey(nameof(TicketSourceId))]
        public virtual UserTicketSource TicketSource { get; set; }

        public int? TicketPriorityId { get; set; }

        [ForeignKey(nameof(TicketPriorityId))]
        public virtual UserTicketPriority TicketPriority { get; set; }

        public int? TicketStatusId { get; set; }

        [ForeignKey(nameof(TicketStatusId))]
        public virtual UserTicketStatus TicketStatus { get; set; }

        public int? AssignedDepartmentId { get; set; }

        [ForeignKey(nameof(AssignedDepartmentId))]
        public virtual Department AssignedDepartment { get; set; }

        public string AssignedManagerId { get; set; }

        [ForeignKey(nameof(AssignedManagerId))]
        public virtual ApplicationUser<string> AssignedManager { get; set; }

        public string AssignedUserId { get; set; }

        [ForeignKey(nameof(AssignedUserId))]
        public virtual ApplicationUser<string> AssignedUser { get; set; }

        public int ProductTypeId { get; set; }

        public string TicketRequesterClientId { get; set; }

        public string TicketRequesterName { get; set; }

        public string TicketRequesterEmail { get; set; }

        public string TicketRequesterPhoneNumber { get; set; }

        public static UserTicket Create(
           string UserDescription,
           DateTime CreateDate,
           string CreateUser,
           string CreateUserName,
           int TicketTypeId,
           int ProductTypeId,
           int TicketPriorityId,
           TicketSourceEnum TicketSourceId,
           TicketStatusEnum TicketStatusId
            )
        {
            var outuserTicket = new UserTicket();
            outuserTicket.UserDescription = UserDescription;
            outuserTicket.CreateDate = CreateDate;
            outuserTicket.CreateUser = CreateUser;
            outuserTicket.CreateUserName = CreateUserName;
            outuserTicket.TicketTypeId = TicketTypeId;
            outuserTicket.ProductTypeId = ProductTypeId;
            outuserTicket.TicketPriorityId = TicketPriorityId;
            outuserTicket.TicketSourceId = (int)TicketSourceId;
            outuserTicket.TicketStatusId = (int)TicketStatusId;
            return outuserTicket;
        }

        public void SetAssignedDepartment(int? departmentId)
        {
            AssignedDepartmentId = departmentId;
        }

        public void SetAssignedManager(string managerId)
        {
            AssignedManagerId = managerId;
        }

        public void SetAssignedUser(string userId)
        {
            AssignedUserId = userId;
        }

        public void SetTicketStatus(int ticketStatusId)
        {
            TicketStatusId = ticketStatusId;
        }


    }
}
