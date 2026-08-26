using CREDIT.Auth.Core.Enum;
using CREDIT.Core.Enum;
using System;

namespace NQDI.Admin.Core.IDto.Notification
{
    //public class UserTicketDto
    //{

    //    public string CreateUser { get; set; }
    //    public string CreateUserName { get; set; }
    //    public string UpdateUser { get; set; }
    //    public string UpdateUserName { get; set; }
    //    public DateTime CreateDate { get; set; }
    //    public DateTime? UpdateDate { get; set; }
    //    public int Id { get; set; }
    //    public TicketStatusEnum Status { get; set; }
    //    public string UserDescription { get; set; }
    //    public string Details { get; set; }
    //    public string LoanNo { get; set; }


    //    public string TicketNumber { get; set; }
    //    public int? TicketTypeId { get; set; }
    //    public int? TicketSourceId { get; set; }
    //    public int? TicketPriorityId { get; set; }
    //    public int? TicketStatusId { get; set; }
    //    public int? AssignedDepartmentId { get; set; }
    //    public string AssignedManagerId { get; set; }
    //    public string AssignedUserId { get; set; }
    //    public int ProductTypeId { get; set; }

    //    public string TicketRequesterClientId { get; set; }
    //    public string TicketRequesterName { get; set; }
    //    public string TicketRequesterEmail { get; set; }
    //    public string TicketRequesterPhoneNumber { get; set; }


    //    public string TicketType { get; set; }
    //    public TicketSourceEnum TicketSource { get; set; }
    //    public TicketPriorityEnum TicketPriority { get; set; }
    //    public DepartmentEnum Department { get; set; }
    //    public ProductTypeEnum ProductType { get; set; }
    //    public string AssignedManagerName { get; set; }
    //    public string AssignedUserName { get; set; }
    //}

    public class UserTicketDto
    {
        public int Id { get; set; }
        public string UserDescription { get; set; }
        public string LoanNo { get; set; }
        public string Details { get; set; }
        public string TicketNumber { get; set; }
        public int? TicketTypeId { get; set; }
        public string TicketType { get; set; } 

        public string CreateUser { get; set; }
        public string CreateUserName { get; set; }


        public string TktCreateByClientId { get; set; }
        public string TktCreateByName { get; set; } 
        public string TktCreateByEmail { get; set; }
        public string TktCreateByPhoneNumber { get; set; }
        

        public int? TicketSourceId { get; set; }
        public string TicketSource { get; set; } 

        public int? TicketPriorityId { get; set; }
        public string TicketPriority { get; set; } 

        public int? TicketStatusId { get; set; }
        public string TicketStatus { get; set; } 

        public int? AssignedDepartmentId { get; set; }
        public string AssignedDepartment { get; set; } 

        public string AssignedManagerId { get; set; }
        public string AssignedManagerName { get; set; } 

        public string AssignedUserId { get; set; }
        public string AssignedUserName { get; set; } 

        public int ProductTypeId { get; set; }
        public string ProductType { get; set; } 

        public string TicketRequesterClientId { get; set; }
        public string TicketRequesterName { get; set; }
        public string TicketRequesterEmail { get; set; }
        public string TicketRequesterPhoneNumber { get; set; }

        public DateTime CreateDate { get; set; }
        public string UpdateUser { get; set; }
        public string UpdateUserName { get; set; }
        public DateTime? UpdateDate { get; set; }
    }
}
